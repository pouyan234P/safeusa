using System.Globalization;
using System.Text.Json;
using safeusa.application.Contracts;

namespace safeusa.Persistence.ExternalApis
{
    /// <summary>
    /// Calls https://api.nhtsa.gov/recalls/recallsByVehicle?make=toyota&model=camry&modelYear=2021
    /// The HttpClient is created by AddHttpClient (see persistenceServicesRegistration).
    /// </summary>
    public class NhtsaRecallClient : INhtsaRecallClient
    {
        private readonly HttpClient _http;

        public NhtsaRecallClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<nhtsaRecallDTO>> GetRecallsForVehicle(string make, string model, int year, CancellationToken ct = default)
        {
            var url = $"recalls/recallsByVehicle?make={Uri.EscapeDataString(make)}" +
                      $"&model={Uri.EscapeDataString(model)}&modelYear={year}";

            return await Get(url, year, ct);
        }

        // https://api.nhtsa.gov/recalls/campaignNumber?campaignNumber=24C001000
        public Task<List<nhtsaRecallDTO>> GetCampaign(string campaignNumber, CancellationToken ct = default) =>
            Get($"recalls/campaignNumber?campaignNumber={Uri.EscapeDataString(campaignNumber.Trim().ToUpperInvariant())}", 0, ct);

        private async Task<List<nhtsaRecallDTO>> Get(string url, int year, CancellationToken ct)
        {
            using var response = await _http.GetAsync(url, ct);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound || response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                return new();                                   // unknown make/model: no recalls
            response.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            if (!doc.RootElement.TryGetProperty("results", out var results))
                return new();

            var list = new List<nhtsaRecallDTO>();
            foreach (var r in results.EnumerateArray())
            {
                list.Add(new nhtsaRecallDTO
                {
                    CampaignNumber = Str(r, "NHTSACampaignNumber"),
                    Manufacturer = Str(r, "Manufacturer"),
                    Make = Str(r, "Make"),
                    Model = Str(r, "Model"),
                    ModelYear = int.TryParse(Str(r, "ModelYear"), out var y) ? y : year,
                    Component = Str(r, "Component"),
                    Summary = Str(r, "Summary"),
                    Consequence = Str(r, "Consequence"),
                    Remedy = Str(r, "Remedy"),
                    Notes = Str(r, "Notes") is { Length: > 0 } n ? n : null,
                    ReportReceivedDate = ParseDate(Str(r, "ReportReceivedDate")),
                    ParkIt = Bool(r, "parkIt"),
                    ParkOutside = Bool(r, "parkOutSide"),
                    RawJson = r.GetRawText()
                });
            }
            return list;
        }

        private static string Str(JsonElement e, string name) =>
            e.TryGetProperty(name, out var v) && v.ValueKind != JsonValueKind.Null ? v.ToString().Trim() : "";

        private static bool Bool(JsonElement e, string name) =>
            e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;

        // NHTSA sends dates as "26/03/2024" (day/month/year); accept a few other shapes just in case.
        private static DateOnly? ParseDate(string s)
        {
            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "yyyyMMdd", "yyyy-MM-ddTHH:mm:ss" };
            return DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                ? DateOnly.FromDateTime(d)
                : null;
        }
    }
}
