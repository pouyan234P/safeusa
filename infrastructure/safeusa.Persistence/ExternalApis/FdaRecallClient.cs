using System.Globalization;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using safeusa.application.Contracts;

namespace safeusa.Persistence.ExternalApis
{
    /// <summary>
    /// Calls https://api.fda.gov/food/enforcement.json (and drug/ and device/enforcement.json, same format)?search=report_date:[20240101+TO+20241231]&limit=1000
    /// Without an API key openFDA allows 1,000 requests a day per IP address; with a free key ("OpenFda:ApiKey") 120,000.
    /// </summary>
    public class FdaRecallClient : IFdaRecallClient
    {
        private const int PageSize = 1000;        // openFDA's maximum
        private const int MaxSkip = 25000;        // openFDA refuses skip above this

        private readonly HttpClient _http;
        private readonly string? _apiKey;

        public FdaRecallClient(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["OpenFda:ApiKey"];
        }

        public Task<List<fdaRecallDTO>> GetReportedSince(DateOnly since, CancellationToken ct = default) =>
            ReportedSince("food", since, ct);

        public Task<List<fdaRecallDTO>> GetDrugsReportedSince(DateOnly since, CancellationToken ct = default) =>
            ReportedSince("drug", since, ct);

        public async Task<List<fdaRecallDTO>> SearchDrugs(string text, CancellationToken ct = default)
        {
            var phrase = Phrase(text);
            var search = $"(product_description:{phrase}+OR+recalling_firm:{phrase}+OR+code_info:{phrase}"
                       + $"+OR+openfda.brand_name:{phrase}+OR+openfda.generic_name:{phrase}+OR+openfda.package_ndc:{phrase})";
            var (list, _) = await Get($"drug/enforcement.json?search={search}&sort=report_date:desc&limit=50", ct);
            return list;
        }

        public Task<List<fdaRecallDTO>> GetDevicesReportedSince(DateOnly since, CancellationToken ct = default) =>
            ReportedSince("device", since, ct);

        public async Task<List<fdaRecallDTO>> SearchDevices(string text, CancellationToken ct = default)
        {
            var phrase = Phrase(text);
            var search = $"(product_description:{phrase}+OR+recalling_firm:{phrase}+OR+code_info:{phrase}+OR+openfda.device_name:{phrase})";
            var (list, _) = await Get($"device/enforcement.json?search={search}&sort=report_date:desc&limit=50", ct);
            return list;
        }

        private async Task<List<fdaRecallDTO>> ReportedSince(string kind, DateOnly since, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var search = $"report_date:[{since:yyyyMMdd}+TO+{today:yyyyMMdd}]";
            var all = new List<fdaRecallDTO>();

            for (int skip = 0; skip <= MaxSkip; skip += PageSize)
            {
                var (page, total) = await Get($"{kind}/enforcement.json?search={search}&limit={PageSize}&skip={skip}", ct);
                all.AddRange(page);
                if (page.Count < PageSize || all.Count >= total) break;
            }
            return all;
        }

        public async Task<List<fdaRecallDTO>> Search(string text, CancellationToken ct = default)
        {
            // Phrase search in the product text or the company name, newest first.
            var phrase = Phrase(text);
            var search = $"(product_description:{phrase}+OR+recalling_firm:{phrase}+OR+code_info:{phrase})";
            var (list, _) = await Get($"food/enforcement.json?search={search}&sort=report_date:desc&limit=50", ct);
            return list;
        }

        private static string Phrase(string text) => Uri.EscapeDataString("\"" + text.Trim().Replace("\"", "") + "\"");

        private async Task<(List<fdaRecallDTO> Results, int Total)> Get(string url, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(_apiKey))
                url += "&api_key=" + Uri.EscapeDataString(_apiKey);

            using var response = await _http.GetAsync(url, ct);
            if (response.StatusCode == HttpStatusCode.NotFound)
                return (new(), 0);                                   // openFDA answers 404 when nothing matches
            response.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            var root = doc.RootElement;
            var total = root.TryGetProperty("meta", out var meta) && meta.TryGetProperty("results", out var r)
                        && r.TryGetProperty("total", out var t) && t.TryGetInt32(out var n) ? n : 0;

            var list = new List<fdaRecallDTO>();
            if (root.TryGetProperty("results", out var results) && results.ValueKind == JsonValueKind.Array)
            {
                foreach (var e in results.EnumerateArray())
                {
                    list.Add(new fdaRecallDTO
                    {
                        RecallNumber = Str(e, "recall_number"),
                        Status = Str(e, "status"),
                        Classification = Str(e, "classification"),
                        ProductDescription = Str(e, "product_description"),
                        ReasonForRecall = Str(e, "reason_for_recall"),
                        RecallingFirm = Str(e, "recalling_firm"),
                        DistributionPattern = Str(e, "distribution_pattern"),
                        CodeInfo = Str(e, "code_info"),
                        ProductQuantity = Str(e, "product_quantity") is { Length: > 0 } q ? q : null,
                        RecallInitiationDate = Date(Str(e, "recall_initiation_date")),
                        ReportDate = Date(Str(e, "report_date")),
                        RawJson = e.GetRawText(),
                        BrandNames = OpenFda(e, "brand_name"),
                        GenericNames = OpenFda(e, "generic_name"),
                        PackageNdcs = OpenFda(e, "package_ndc"),
                        Upcs = OpenFda(e, "upc"),
                        DeviceNames = OpenFda(e, "device_name")
                    });
                }
            }
            return (list, total);
        }

        private static string Str(JsonElement e, string name) =>
            e.TryGetProperty(name, out var v) && v.ValueKind != JsonValueKind.Null ? v.ToString().Trim() : "";

        // "openfda": { "brand_name": ["Tylenol"], "package_ndc": ["50580-449-01", ...] }
        private static List<string> OpenFda(JsonElement e, string name) =>
            e.TryGetProperty("openfda", out var o) && o.ValueKind == JsonValueKind.Object
            && o.TryGetProperty(name, out var a) && a.ValueKind == JsonValueKind.Array
                ? a.EnumerateArray().Select(x => x.ToString().Trim()).Where(x => x.Length > 0).Distinct().ToList()
                : new();

        // openFDA dates look like "20240529".
        private static DateOnly? Date(string s) =>
            DateOnly.TryParseExact(s, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;
    }
}
