using System.Globalization;
using System.Text.Json;
using safeusa.application.Contracts;

namespace safeusa.Persistence.ExternalApis
{
    /// <summary>
    /// Calls https://www.saferproducts.gov/RestWebServices/Recall?format=json&...
    /// The HttpClient is created by AddHttpClient (see persistenceServicesRegistration).
    /// </summary>
    public class CpscRecallClient : ICpscRecallClient
    {
        private readonly HttpClient _http;

        public CpscRecallClient(HttpClient http)
        {
            _http = http;
        }

        public Task<List<cpscRecallDTO>> GetPublishedSince(DateOnly since, CancellationToken ct = default) =>
            Get($"Recall?format=json&LastPublishDateStart={since:yyyy-MM-dd}", ct);

        public Task<List<cpscRecallDTO>> Search(string? upc, string? model, string? productName, CancellationToken ct = default)
        {
            var query = "Recall?format=json";
            if (!string.IsNullOrWhiteSpace(upc)) query += "&UPC=" + Uri.EscapeDataString(upc.Trim());
            if (!string.IsNullOrWhiteSpace(model)) query += "&ProductModel=" + Uri.EscapeDataString(model.Trim());
            if (!string.IsNullOrWhiteSpace(productName)) query += "&ProductName=" + Uri.EscapeDataString(productName.Trim());
            return Get(query, ct);
        }

        private async Task<List<cpscRecallDTO>> Get(string url, CancellationToken ct)
        {
            using var response = await _http.GetAsync(url, ct);
            response.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
                return new();

            var list = new List<cpscRecallDTO>();
            foreach (var r in doc.RootElement.EnumerateArray())
            {
                list.Add(new cpscRecallDTO
                {
                    RecallNumber = Str(r, "RecallNumber") is { Length: > 0 } n ? n : Str(r, "RecallID"),
                    RecallDate = Date(Str(r, "RecallDate")),
                    LastPublishDate = DateTime.TryParse(Str(r, "LastPublishDate"), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var lp) ? lp : null,
                    Title = Str(r, "Title"),
                    Description = Str(r, "Description"),
                    Url = Str(r, "URL"),
                    ImageUrl = Names(r, "Images", "URL").FirstOrDefault(),
                    ConsumerContact = Str(r, "ConsumerContact") is { Length: > 0 } c ? c : null,
                    Manufacturers = Names(r, "Manufacturers", "Name"),
                    Hazards = Names(r, "Hazards", "Name"),
                    Remedies = Names(r, "Remedies", "Name"),
                    RemedyOptions = Names(r, "RemedyOptions", "Option"),
                    Upcs = Names(r, "ProductUPCs", "UPC"),
                    Products = Array(r, "Products").Select(p => new cpscProductDTO
                    {
                        Name = Str(p, "Name"),
                        Description = Str(p, "Description") is { Length: > 0 } d ? d : null,
                        Model = Str(p, "Model") is { Length: > 0 } m ? m : null,
                        NumberOfUnits = Str(p, "NumberOfUnits") is { Length: > 0 } u ? u : null
                    }).ToList(),
                    RawJson = r.GetRawText()
                });
            }
            return list;
        }

        private static IEnumerable<JsonElement> Array(JsonElement e, string name) =>
            e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array ? v.EnumerateArray() : Enumerable.Empty<JsonElement>();

        private static List<string> Names(JsonElement e, string array, string field) =>
            Array(e, array).Select(x => Str(x, field)).Where(s => s.Length > 0).ToList();

        private static string Str(JsonElement e, string name) =>
            e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind != JsonValueKind.Null
                ? v.ToString().Trim()
                : "";

        private static DateOnly? Date(string s) =>
            DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? DateOnly.FromDateTime(d) : null;
    }
}
