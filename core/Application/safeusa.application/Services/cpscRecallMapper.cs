using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using safeusa.application.Contracts;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Services
{
    /// <summary>Turns a CPSC recall into our Recall + RecallProducts. No database, easy to test.</summary>
    public static partial class cpscRecallMapper
    {
        public static Recall NewRecall(cpscRecallDTO dto, DateTime now)
        {
            var recall = new Recall
            {
                Source = RecallSource.CPSC,
                ExternalId = dto.RecallNumber,
                Category = RecallCategory.ConsumerProduct,
                Status = RecallStatus.Active,
                RecallDate = dto.RecallDate ?? DateOnly.FromDateTime(now),
                DistributionStates = "ALL",
                FirstSeenAt = now,
                LastSyncedAt = now
            };
            Apply(recall, dto, now);
            foreach (var p in Products(dto)) recall.Products.Add(p);
            return recall;
        }

        /// <summary>Copy the text fields. Used for new recalls and when CPSC amends one.</summary>
        public static void Apply(Recall recall, cpscRecallDTO dto, DateTime now)
        {
            recall.Title = Cut(dto.Title, 500);
            recall.Description = dto.Description;
            recall.Hazard = dto.Hazards.Count > 0 ? string.Join(" ", dto.Hazards) : null;
            recall.Remedy = dto.Remedies.Count > 0 ? string.Join(" ", dto.Remedies) : null;
            recall.ConsumerAction = dto.RemedyOptions.Count > 0
                ? $"{string.Join(", ", dto.RemedyOptions)}. {dto.ConsumerContact}".Trim()
                : dto.ConsumerContact;
            recall.ManufacturerName = dto.Manufacturers.Count > 0 ? Cut(string.Join(", ", dto.Manufacturers), 200) : null;
            recall.RiskLevel = Risk(dto);
            recall.SourceUrl = Cut(dto.Url.Length > 0 ? dto.Url : $"https://www.cpsc.gov/Recalls?search={dto.RecallNumber}", 1000);
            recall.ImageUrl = dto.ImageUrl is null ? null : Cut(dto.ImageUrl, 1000);
            recall.RawJson = dto.RawJson;
            recall.ContentHash = Hash(dto);
            recall.SourceUpdatedAt = dto.LastPublishDate;
        }

        /// <summary>
        /// One RecallProduct per UPC and per model number (these give confirmed matches).
        /// A product with neither is still saved with its name, so users see it, but it can't be matched.
        /// </summary>
        public static List<RecallProduct> Products(cpscRecallDTO dto)
        {
            var list = new List<RecallProduct>();
            var firstName = dto.Products.Select(p => p.Name).FirstOrDefault(n => n.Length > 0) ?? dto.Title;

            foreach (var upc in dto.Upcs.Select(CleanUpc).Where(u => u is not null).Distinct())
                list.Add(new RecallProduct { Upc = upc, ProductDescription = Cut(firstName, 1000) });

            foreach (var product in dto.Products)
            {
                var models = ModelNumbers(product.Model);
                foreach (var model in models)
                    list.Add(new RecallProduct { ModelNumber = model, ProductDescription = Cut(product.Name, 1000) });

                if (models.Count == 0 && product.Name.Length > 0)
                    list.Add(new RecallProduct { ProductDescription = Cut(Describe(product), 1000) });
            }

            // The same model number can appear in several products: keep one.
            return list
                .GroupBy(p => (p.Upc, p.ModelNumber, Key: p.Upc is null && p.ModelNumber is null ? p.ProductDescription : null))
                .Select(g => g.First())
                .ToList();
        }

        /// <summary>
        /// "Model numbers 1234567 and AB-200; NP-300" → ["1234567", "AB-200", "NP-300"].
        /// Keeps words with a digit that look like model numbers, and skips years, sizes and short numbers,
        /// because a wrong model number would send a false alert.
        /// </summary>
        public static List<string> ModelNumbers(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new();

            var result = new List<string>();
            foreach (Match m in Tokens().Matches(text))
            {
                var t = m.Value.Trim('.', '-', '/');
                if (t.Length < 4 || t.Length > 30) continue;
                if (!t.Any(char.IsDigit)) continue;
                if (t.All(char.IsDigit) && (t.Length < 5 || Year().IsMatch(t))) continue;   // "2024", "100"
                if (Units().IsMatch(t)) continue;                                           // "12-inch", "2-pack", "16oz"
                var normalized = TextNormalizer.Normalize(t)!;
                if (!result.Contains(normalized)) result.Add(normalized);
            }
            return result;
        }

        /// <summary>Digits only, 8–14 long (UPC-A, EAN-13, GTIN-14), otherwise null.</summary>
        public static string? CleanUpc(string? raw)
        {
            if (raw is null) return null;
            var digits = new string(raw.Where(char.IsDigit).ToArray());
            return digits.Length is >= 8 and <= 14 ? digits : null;
        }

        // CPSC has no risk level field. Hazards that can kill or badly hurt are Serious, the rest Moderate.
        private static RiskLevel Risk(cpscRecallDTO dto)
        {
            var text = (dto.Title + " " + string.Join(" ", dto.Hazards)).ToLowerInvariant();
            string[] serious = { "death", "deaths", "fatal", "suffocat", "strangulat", "chok", "entrap", "fire", "burn",
                                 "electrocut", "shock", "poison", "ingest", "drown", "tip-over", "tip over", "fall", "crash", "lead" };
            return serious.Any(text.Contains) ? RiskLevel.Serious : RiskLevel.Moderate;
        }

        private static string Describe(cpscProductDTO p) =>
            string.IsNullOrWhiteSpace(p.Model) ? p.Name : $"{p.Name} ({p.Model})";

        private static string Hash(cpscRecallDTO dto) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("|",
                dto.Title, dto.Description, string.Join(",", dto.Hazards), string.Join(",", dto.Remedies),
                string.Join(",", dto.Upcs), string.Join(",", dto.Products.Select(p => p.Name + ":" + p.Model))))));

        private static string Cut(string s, int max) => s.Length <= max ? s : s[..max];

        [GeneratedRegex(@"[A-Za-z0-9][A-Za-z0-9.\-/]*")]
        private static partial Regex Tokens();

        [GeneratedRegex(@"^(19|20)\d\d$")]
        private static partial Regex Year();

        [GeneratedRegex(@"(inch|in\.|pack|pk|pcs|pc|oz|lbs?|ft|cm|mm|ml|mph|volts?|watts?|years?|months?|yrs?|mos?|ct)$", RegexOptions.IgnoreCase)]
        private static partial Regex Units();
    }
}
