using System.Globalization;
using System.IO.Compression;
using System.Text;
using Microsoft.Extensions.Configuration;
using safeusa.application.Contracts;

namespace safeusa.Persistence.ExternalApis
{
    /// <summary>
    /// Downloads NHTSA's recall file (a zip with one tab-separated text file, no header line), keeps only tire (T),
    /// child seat (C) and equipment (E) campaigns with a line in the date window. The column order is NHTSA's published layout (RCL.txt).
    /// The file is large, so it goes to a temporary file and is read line by line.
    /// </summary>
    public class NhtsaEquipmentRecallClient : INhtsaEquipmentRecallClient
    {
        public const string DefaultUrl = "https://static.nhtsa.gov/odi/ffdd/rcl/FLAT_RCL.zip";

        // Column positions in FLAT_RCL (0-based), from NHTSA's RCL.txt.
        private const int CAMPNO = 1, MAKETXT = 2, MODELTXT = 3, YEARTXT = 4, COMPNAME = 6, MFGNAME = 7,
                          BGMAN = 8, ENDMAN = 9, RCLTYPECD = 10, POTAFF = 11, RCDATE = 15, DATEA = 16,
                          DESC_DEFECT = 19, CONSEQUENCE_DEFECT = 20, CORRECTIVE_ACTION = 21, NOTES = 22,
                          MFR_COMP_DESC = 25, MFR_COMP_PTNO = 26;

        private readonly HttpClient _http;
        private readonly string _url;

        public NhtsaEquipmentRecallClient(HttpClient http, IConfiguration config)
        {
            _http = http;
            _url = config["NhtsaEquipment:FileUrl"] is { Length: > 0 } u ? u : DefaultUrl;
        }

        public async Task<List<nhtsaEquipmentRowDTO>> GetEquipmentRecallsSince(DateOnly since, CancellationToken ct = default)
        {
            var temp = Path.GetTempFileName();
            try
            {
                using (var response = await _http.GetAsync(_url, HttpCompletionOption.ResponseHeadersRead, ct))
                {
                    response.EnsureSuccessStatusCode();
                    await using var file = File.Create(temp);
                    await response.Content.CopyToAsync(file, ct);
                }

                using var zip = ZipFile.OpenRead(temp);
                var entry = zip.Entries.FirstOrDefault(e => e.Name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                            ?? throw new InvalidDataException("The NHTSA recall zip has no .txt file.");

                // Keep every tire / car seat / equipment line (vehicles, the biggest part, are skipped), then return whole campaigns that have
                // at least one line in the window. When NHTSA adds a model to an old campaign, only the new line
                // has a new date, and we need all lines to rebuild that recall.
                var all = new List<nhtsaEquipmentRowDTO>();
                var recent = new HashSet<string>();
                using var reader = new StreamReader(entry.Open(), Encoding.Latin1);
                string? line;
                while ((line = await reader.ReadLineAsync(ct)) != null)
                {
                    var row = Parse(line);
                    if (row is null || row.Type is not ('C' or 'T' or 'E')) continue;
                    all.Add(row);
                    if (Max(row.ReportDate, row.RecordDate) is { } date && date >= since)
                        recent.Add(row.CampaignNumber);
                }
                return all.Where(r => recent.Contains(r.CampaignNumber)).ToList();
            }
            finally
            {
                try { File.Delete(temp); } catch (IOException) { }
            }
        }

        public static nhtsaEquipmentRowDTO? Parse(string line)
        {
            var c = line.Split('\t');
            if (c.Length <= CORRECTIVE_ACTION) return null;      // broken or empty line
            string Col(int i) => i < c.Length ? c[i].Trim() : "";

            var campaign = Col(CAMPNO);
            if (campaign.Length == 0) return null;
            var type = Col(RCLTYPECD) is { Length: 1 } t ? char.ToUpperInvariant(t[0])
                     : campaign.Length >= 3 ? char.ToUpperInvariant(campaign[2])    // "24C001000": the letter is the type
                     : ' ';

            return new nhtsaEquipmentRowDTO
            {
                CampaignNumber = campaign,
                Type = type,
                Make = Col(MAKETXT),
                Model = Col(MODELTXT),
                Year = int.TryParse(Col(YEARTXT), out var y) && y is > 1900 and < 9000 ? y : null,
                Component = Col(COMPNAME),
                Manufacturer = Col(MFGNAME),
                ManufacturedFrom = Date(Col(BGMAN)),
                ManufacturedTo = Date(Col(ENDMAN)),
                PotentiallyAffected = int.TryParse(Col(POTAFF), out var n) ? n : null,
                ReportDate = Date(Col(RCDATE)),
                RecordDate = Date(Col(DATEA)),
                Defect = Col(DESC_DEFECT),
                Consequence = Col(CONSEQUENCE_DEFECT),
                CorrectiveAction = Col(CORRECTIVE_ACTION),
                Notes = Col(NOTES),
                ComponentDescription = Col(MFR_COMP_DESC),
                PartNumber = Col(MFR_COMP_PTNO)
            };
        }

        // Dates in the file look like "20240115".
        private static DateOnly? Date(string s) =>
            DateOnly.TryParseExact(s, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

        private static DateOnly? Max(DateOnly? a, DateOnly? b) => a is null ? b : b is null ? a : (a > b ? a : b);
    }
}
