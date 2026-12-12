using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using safeusa.application.Contracts;

namespace safeusa.Persistence.ExternalApis
{
    /// <summary>
    /// Calls https://www.fsis.usda.gov/fsis/api/recall/v/1. The API has no date filter or search and returns every
    /// recall in one JSON list, so we download it and filter here. Missing fields are read as empty, never as an error.
    /// </summary>
    public partial class FsisRecallClient : IFsisRecallClient
    {
        // Searches reuse the last download for a while, so users typing in the lookup don't download everything each time.
        private static readonly SemaphoreSlim CacheLock = new(1, 1);
        private static (DateTime At, List<fsisRecallDTO> List)? _cache;
        private static readonly TimeSpan CacheFor = TimeSpan.FromMinutes(30);

        private readonly HttpClient _http;

        public FsisRecallClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<fsisRecallDTO>> GetChangedSince(DateOnly since, CancellationToken ct = default)
        {
            var all = await Download(ct);                         // the nightly sync always downloads fresh data
            return all.Where(r => (r.LastModified ?? r.RecallDate) is { } d && d >= since).ToList();
        }

        public async Task<List<fsisRecallDTO>> Search(string text, CancellationToken ct = default)
        {
            var all = await Cached(ct);
            var t = text.Trim();
            bool Has(string s) => s.Contains(t, StringComparison.OrdinalIgnoreCase);
            return all.Where(r => Has(r.Title) || Has(r.ProductItems) || Has(r.Establishment) || Has(r.Summary))
                      .OrderByDescending(r => r.RecallDate)
                      .Take(50)
                      .ToList();
        }

        private async Task<List<fsisRecallDTO>> Cached(CancellationToken ct)
        {
            await CacheLock.WaitAsync(ct);
            try
            {
                if (_cache is { } c && DateTime.UtcNow - c.At < CacheFor) return c.List;
            }
            finally { CacheLock.Release(); }
            return await Download(ct);
        }

        private async Task<List<fsisRecallDTO>> Download(CancellationToken ct)
        {
            using var response = await _http.GetAsync("fsis/api/recall/v/1", ct);
            if (response.StatusCode == HttpStatusCode.NotFound) return new();
            response.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            var items = doc.RootElement.ValueKind == JsonValueKind.Array
                ? doc.RootElement
                : doc.RootElement.EnumerateObject().Select(p => p.Value).FirstOrDefault(v => v.ValueKind == JsonValueKind.Array);

            var list = new List<fsisRecallDTO>();
            if (items.ValueKind == JsonValueKind.Array)
            {
                foreach (var e in items.EnumerateArray())
                {
                    if (e.ValueKind != JsonValueKind.Object) continue;
                    var dto = new fsisRecallDTO
                    {
                        RecallNumber = Str(e, "field_recall_number"),
                        Title = Str(e, "field_title"),
                        RecallType = Str(e, "field_recall_type"),
                        Classification = Str(e, "field_recall_classification"),
                        RiskLevel = Str(e, "field_risk_level"),
                        Reason = Str(e, "field_recall_reason"),
                        ProductItems = PlainText(Str(e, "field_product_items")),
                        Summary = PlainText(Str(e, "field_summary")),
                        States = Str(e, "field_states"),
                        Establishment = Str(e, "field_establishment"),
                        Active = Bool(Str(e, "field_active_notice")),
                        RecallDate = Date(Str(e, "field_recall_date")),
                        ClosedDate = Date(Str(e, "field_closed_date")),
                        LastModified = Date(Str(e, "field_last_modified_date")),
                        Language = Str(e, "langcode"),
                        RawJson = e.GetRawText()
                    };
                    // FSIS also publishes Spanish copies of the same recalls: keep English only.
                    if (dto.Language.Length > 0 && !dto.Language.StartsWith("en", StringComparison.OrdinalIgnoreCase)) continue;
                    if (dto.Title.Length == 0) continue;
                    list.Add(dto);
                }
            }

            await CacheLock.WaitAsync(ct);
            try { _cache = (DateTime.UtcNow, list); }
            finally { CacheLock.Release(); }
            return list;
        }

        private static string Str(JsonElement e, string name) =>
            e.TryGetProperty(name, out var v) && v.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined)
                ? (v.ValueKind == JsonValueKind.Array ? string.Join(", ", v.EnumerateArray().Select(x => x.ToString())) : v.ToString()).Trim()
                : "";

        private static bool? Bool(string s) => s.ToLowerInvariant() switch
        {
            "true" or "1" or "yes" => true,
            "false" or "0" or "no" => false,
            _ => null
        };

        private static readonly string[] DateFormats = { "yyyy-MM-dd", "MM/dd/yyyy", "M/d/yyyy", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd HH:mm:ss", "yyyyMMdd" };

        private static DateOnly? Date(string s)
        {
            if (s.Length == 0) return null;
            if (DateTime.TryParseExact(s, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var d)) return DateOnly.FromDateTime(d);
            if (DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var o)) return DateOnly.FromDateTime(o.UtcDateTime);
            return null;
        }

        // "<p>Acme Foods&nbsp;recalls ...</p>" → "Acme Foods recalls ..."
        private static string PlainText(string html)
        {
            if (html.Length == 0) return "";
            var s = Breaks().Replace(html, "\n");
            s = Tags().Replace(s, "");
            s = WebUtility.HtmlDecode(s).Replace(' ', ' ');
            s = BlankLines().Replace(s, "\n");
            return s.Trim();
        }

        [GeneratedRegex(@"<\s*(br|/p|/li|/div)\s*/?>", RegexOptions.IgnoreCase)]
        private static partial Regex Breaks();

        [GeneratedRegex(@"<[^>]+>")]
        private static partial Regex Tags();

        [GeneratedRegex(@"[ \t]*\n\s*")]
        private static partial Regex BlankLines();
    }
}
