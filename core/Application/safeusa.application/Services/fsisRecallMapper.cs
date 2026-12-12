using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using safeusa.application.Contracts;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Services
{
    /// <summary>
    /// Turns a USDA FSIS recall (meat, poultry, eggs) into our Recall + RecallProducts.
    /// Matching is by UPC found in the product text, like FDA food. The establishment number ("EST. 12345",
    /// printed inside the USDA mark of inspection) is shown to the user, but not matched: one plant makes many products.
    /// </summary>
    public static partial class fsisRecallMapper
    {
        public const string SourcePage = "https://www.fsis.usda.gov/recalls";

        public static string ExternalId(fsisRecallDTO dto) =>
            dto.RecallNumber.Length > 0
                ? dto.RecallNumber
                // Public health alerts may have no number: make a stable one from the title and date.
                : "PHA-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{dto.Title}|{dto.RecallDate}")))[..12];

        public static Recall NewRecall(fsisRecallDTO dto, DateTime now)
        {
            var recall = new Recall
            {
                Source = RecallSource.USDA_FSIS,
                ExternalId = ExternalId(dto),
                Category = RecallCategory.MeatPoultry,
                FirstSeenAt = now,
                LastSyncedAt = now
            };
            Apply(recall, dto);
            foreach (var p in Products(dto)) recall.Products.Add(p);
            return recall;
        }

        public static void Apply(Recall recall, fsisRecallDTO dto)
        {
            recall.Title = fdaRecallMapper.Cut(dto.Title, 500);

            var est = EstablishmentNumbers(dto);
            var description = dto.Summary.Length > 0 ? dto.Summary : dto.Title;
            if (dto.ProductItems.Length > 0) description += $"\n\nProducts: {dto.ProductItems}";
            if (est.Count > 0) description += $"\n\nEstablishment number (inside the USDA mark of inspection): {string.Join(", ", est)}";
            recall.Description = description;

            recall.Hazard = dto.Reason.Length > 0 ? dto.Reason : null;
            recall.Remedy = "Do not eat it. Throw it away or return it to the store where you bought it.";
            recall.ConsumerAction = est.Count > 0
                ? $"Check the package: the establishment number {string.Join(" or ", est)} is inside the USDA mark of inspection. Also check the dates and product name."
                : "Check the product name, package size and dates on your package against this recall.";
            recall.ManufacturerName = dto.Establishment.Length > 0 ? fdaRecallMapper.Cut(dto.Establishment, 200) : null;
            recall.RiskLevel = Risk(dto);
            recall.Status = Status(dto);
            recall.RecallDate = dto.RecallDate ?? dto.LastModified ?? DateOnly.FromDateTime(DateTime.UtcNow);
            recall.PublishedDate = dto.RecallDate;
            recall.DistributionStates = fdaRecallMapper.States(dto.States);
            recall.SourceUrl = SourcePage;
            recall.RawJson = dto.RawJson;
            recall.ContentHash = Hash(dto);
        }

        /// <summary>One row per UPC in the text; otherwise one row for display.</summary>
        public static List<RecallProduct> Products(fsisRecallDTO dto)
        {
            var description = fdaRecallMapper.Cut(dto.ProductItems.Length > 0 ? dto.ProductItems : dto.Title, 1000);
            var est = EstablishmentNumbers(dto);
            var lots = est.Count > 0 ? string.Join(", ", est) : null;
            var upcs = fdaRecallMapper.Upcs(dto.ProductItems, dto.Summary);

            if (upcs.Count == 0)
                return new() { new RecallProduct { ProductDescription = description, LotCodes = lots } };
            return upcs.Select(u => new RecallProduct { Upc = u, ProductDescription = description, LotCodes = lots }).ToList();
        }

        /// <summary>"EST. 12345", "establishment number “P-6789”", "EST. M1234A" → ["EST. 12345", "EST. P-6789", ...]</summary>
        public static List<string> EstablishmentNumbers(fsisRecallDTO dto)
        {
            var result = new List<string>();
            foreach (var text in new[] { dto.ProductItems, dto.Summary })
                foreach (Match m in Est().Matches(text ?? ""))
                {
                    var code = "EST. " + m.Groups[1].Value.ToUpperInvariant();
                    if (!result.Contains(code)) result.Add(code);
                }
            return result;
        }

        // "High - Class I" / "Class I" → Serious, Class II → Moderate, Class III → Low. A public health alert isn't a recall: Moderate.
        private static RiskLevel Risk(fsisRecallDTO dto)
        {
            var t = $"{dto.RiskLevel} {dto.Classification}".ToUpperInvariant();
            if (t.Contains("CLASS III") || t.Contains("MARGINAL")) return RiskLevel.Low;
            if (t.Contains("CLASS II") || t.StartsWith("LOW")) return RiskLevel.Moderate;
            if (t.Contains("CLASS I") || t.StartsWith("HIGH")) return RiskLevel.Serious;
            if (t.Contains("PUBLIC HEALTH ALERT") || dto.RecallType.Contains("Public Health Alert", StringComparison.OrdinalIgnoreCase)) return RiskLevel.Moderate;
            return RiskLevel.Unknown;
        }

        private static RecallStatus Status(fsisRecallDTO dto)
        {
            if (dto.ClosedDate != null || dto.RecallType.Contains("Closed", StringComparison.OrdinalIgnoreCase) || dto.Active == false)
                return RecallStatus.Completed;
            if (dto.Active == true || dto.RecallType.Contains("Active", StringComparison.OrdinalIgnoreCase) || dto.RecallType.Contains("Alert", StringComparison.OrdinalIgnoreCase))
                return RecallStatus.Active;
            return RecallStatus.Unknown;
        }

        private static string Hash(fsisRecallDTO dto) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("|",
                dto.Title, dto.RecallType, dto.Classification, dto.RiskLevel, dto.Reason, dto.ProductItems, dto.Summary,
                dto.States, dto.Active, dto.ClosedDate))));

        [GeneratedRegex(@"\b(?:EST\.?|establishment\s+(?:number|no\.?|#))\s*(?:No\.?|#|number)?\s*[""'“”‘’]?\s*((?:[PVMG]-?)?\d{1,6}[A-Z]?)\b", RegexOptions.IgnoreCase)]
        private static partial Regex Est();
    }
}
