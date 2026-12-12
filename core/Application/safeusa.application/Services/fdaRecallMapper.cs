using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using safeusa.application.Contracts;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Services
{
    /// <summary>Turns an openFDA food recall (free text) into our Recall + RecallProducts. No database, easy to test.</summary>
    public static partial class fdaRecallMapper
    {
        public const string SourcePage = "https://www.accessdata.fda.gov/scripts/ires/index.cfm";   // FDA Enforcement Report search

        public static Recall NewRecall(fdaRecallDTO dto, DateTime now)
        {
            var recall = new Recall
            {
                Source = RecallSource.OpenFDA,
                ExternalId = dto.RecallNumber,
                Category = RecallCategory.Food,
                FirstSeenAt = now,
                LastSyncedAt = now
            };
            Apply(recall, dto);
            foreach (var p in Products(dto)) recall.Products.Add(p);
            return recall;
        }

        /// <summary>Copy the fields. Used for new recalls and when FDA updates one (e.g. status becomes Completed).</summary>
        public static void Apply(Recall recall, fdaRecallDTO dto)
        {
            recall.Title = Cut($"{ShortProduct(dto.ProductDescription)} recalled: {FirstSentence(dto.ReasonForRecall)}", 500);
            recall.Description = string.IsNullOrWhiteSpace(dto.CodeInfo)
                ? dto.ProductDescription
                : $"{dto.ProductDescription}\n\nLot codes / dates: {dto.CodeInfo}";
            recall.Hazard = dto.ReasonForRecall.Length > 0 ? dto.ReasonForRecall : null;
            recall.Remedy = "Do not eat it. Throw it away or return it to the store where you bought it for a refund.";
            recall.ConsumerAction = string.IsNullOrWhiteSpace(dto.CodeInfo)
                ? "Check the product name and package size."
                : "Check the lot code and best-by date on your package against the recall.";
            recall.ManufacturerName = dto.RecallingFirm.Length > 0 ? Cut(dto.RecallingFirm, 200) : null;
            recall.RiskLevel = Risk(dto.Classification);
            recall.Status = Status(dto.Status);
            recall.RecallDate = dto.RecallInitiationDate ?? dto.ReportDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
            recall.PublishedDate = dto.ReportDate;
            recall.DistributionStates = States(dto.DistributionPattern);
            recall.SourceUrl = SourcePage;
            recall.RawJson = dto.RawJson;
            recall.ContentHash = Hash(dto);
        }

        /// <summary>One RecallProduct per UPC found in the text. Without a UPC, one product with the text, for display only.</summary>
        public static List<RecallProduct> Products(fdaRecallDTO dto)
        {
            var description = Cut(dto.ProductDescription, 1000);
            var lots = string.IsNullOrWhiteSpace(dto.CodeInfo) ? null : dto.CodeInfo;
            var upcs = Upcs(dto.ProductDescription, dto.CodeInfo);

            if (upcs.Count == 0)
                return new() { new RecallProduct { ProductDescription = description, LotCodes = lots } };

            return upcs.Select(u => new RecallProduct { Upc = u, ProductDescription = description, LotCodes = lots }).ToList();
        }

        /// <summary>
        /// Barcodes in FDA text: after "UPC"/"GTIN"/"EAN" ("UPC 0 12345 67890 5", "UPCs: 012345678905 and 012345678912"),
        /// plus plain 12–13 digit numbers in the product description. Each UPC-A also gets its EAN-13 form
        /// (leading 0) and the other way round, because labels and FDA texts write the same code both ways.
        /// </summary>
        public static List<string> Upcs(string productDescription, string codeInfo)
        {
            var found = new List<string>();

            foreach (var text in new[] { productDescription, codeInfo })
                foreach (Match m in KeywordUpcs().Matches(text ?? ""))
                    foreach (var piece in Separators().Split(m.Groups[1].Value))
                        found.Add(new string(piece.Where(char.IsDigit).ToArray()));

            foreach (Match m in PlainUpc().Matches(productDescription ?? ""))
                found.Add(m.Value);

            var result = new List<string>();
            foreach (var digits in found.Where(d => d.Length is >= 12 and <= 14))
            {
                Add(result, digits);
                if (digits.Length == 12) Add(result, "0" + digits);
                if (digits.Length == 13 && digits[0] == '0') Add(result, digits[1..]);
            }
            return result;
        }

        /// <summary>"Nationwide" → "ALL"; "Distributed in CA, NV and Arizona" → "CA,NV,AZ"; nothing found → null.</summary>
        public static string? States(string pattern)
        {
            if (string.IsNullOrWhiteSpace(pattern)) return null;
            var lower = pattern.ToLowerInvariant();
            if (lower.Contains("nationwide") || lower.Contains("nation wide") || lower.Contains("all states") || lower.Contains("all 50"))
                return "ALL";

            var codes = new List<string>();
            foreach (var (name, code) in StateNames)
                if (Regex.IsMatch(pattern, $@"\b{name}\b", RegexOptions.IgnoreCase) && !codes.Contains(code))
                    codes.Add(code);
            foreach (Match m in TwoLetters().Matches(pattern))
                if (StateCodes.Contains(m.Value) && !codes.Contains(m.Value))
                    codes.Add(m.Value);

            return codes.Count == 0 ? null : Cut(string.Join(",", codes), 400);
        }

        // FDA classes: I = can cause serious harm or death, II = temporary or reversible harm, III = unlikely to harm.
        public static RiskLevel Risk(string classification) => classification.Trim().ToUpperInvariant() switch
        {
            "CLASS III" => RiskLevel.Low,
            "CLASS II" => RiskLevel.Moderate,
            "CLASS I" => RiskLevel.Serious,
            _ => RiskLevel.Unknown
        };

        public static RecallStatus Status(string status) => status.Trim().ToLowerInvariant() switch
        {
            "ongoing" => RecallStatus.Active,
            "completed" or "terminated" => RecallStatus.Completed,
            _ => RecallStatus.Unknown
        };

        // "Acme Chicken Nuggets, 2 lb bag, UPC ..." → "Acme Chicken Nuggets"
        public static string ShortProduct(string description)
        {
            var first = description.Split(new[] { ',', ';', '\n' }, 2)[0].Trim();
            return first.Length == 0 ? "Food product" : Cut(first, 150);
        }

        public static string FirstSentence(string text)
        {
            var s = text.Split(new[] { ". ", "\n" }, 2, StringSplitOptions.None)[0].Trim().TrimEnd('.');
            return Cut(s, 200);
        }

        public static string Hash(fdaRecallDTO dto) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("|",
                dto.Status, dto.Classification, dto.ProductDescription, dto.ReasonForRecall, dto.DistributionPattern, dto.CodeInfo,
                string.Join(",", dto.PackageNdcs), string.Join(",", dto.Upcs)))));

        public static string Cut(string s, int max) => s.Length <= max ? s : s[..max];

        private static void Add(List<string> list, string upc) { if (!list.Contains(upc)) list.Add(upc); }

        // "UPC", "UPCs:", "U.P.C. #", "GTIN", "EAN" followed by digits, spaces, dashes, commas, "and", "&", "/"
        [GeneratedRegex(@"(?:U\.?P\.?C\.?s?|GTINs?|EANs?)\s*(?:codes?|numbers?|nos?\.?|#)?\s*[:#]?\s*((?:\d[\d\s\-]*\d)(?:\s*(?:,|;|/|&|and|or)\s*(?:\d[\d\s\-]*\d))*)", RegexOptions.IgnoreCase)]
        private static partial Regex KeywordUpcs();

        [GeneratedRegex(@"\s*(?:,|;|/|&|\band\b|\bor\b)\s*", RegexOptions.IgnoreCase)]
        private static partial Regex Separators();

        [GeneratedRegex(@"(?<![\d\-])\d{12,13}(?![\d\-])")]
        private static partial Regex PlainUpc();

        [GeneratedRegex(@"\b[A-Z]{2}\b")]
        private static partial Regex TwoLetters();

        private static readonly HashSet<string> StateCodes = new()
        {
            "AL","AK","AZ","AR","CA","CO","CT","DE","FL","GA","HI","ID","IL","IN","IA","KS","KY","LA","ME","MD","MA","MI","MN","MS","MO",
            "MT","NE","NV","NH","NJ","NM","NY","NC","ND","OH","OK","OR","PA","RI","SC","SD","TN","TX","UT","VT","VA","WA","WV","WI","WY","DC","PR"
        };

        private static readonly (string Name, string Code)[] StateNames =
        {
            ("Alabama","AL"),("Alaska","AK"),("Arizona","AZ"),("Arkansas","AR"),("California","CA"),("Colorado","CO"),("Connecticut","CT"),
            ("Delaware","DE"),("Florida","FL"),("Georgia","GA"),("Hawaii","HI"),("Idaho","ID"),("Illinois","IL"),("Indiana","IN"),("Iowa","IA"),
            ("Kansas","KS"),("Kentucky","KY"),("Louisiana","LA"),("Maine","ME"),("Maryland","MD"),("Massachusetts","MA"),("Michigan","MI"),
            ("Minnesota","MN"),("Mississippi","MS"),("Missouri","MO"),("Montana","MT"),("Nebraska","NE"),("Nevada","NV"),("New Hampshire","NH"),
            ("New Jersey","NJ"),("New Mexico","NM"),("New York","NY"),("North Carolina","NC"),("North Dakota","ND"),("Ohio","OH"),("Oklahoma","OK"),
            ("Oregon","OR"),("Pennsylvania","PA"),("Rhode Island","RI"),("South Carolina","SC"),("South Dakota","SD"),("Tennessee","TN"),
            ("Texas","TX"),("Utah","UT"),("Vermont","VT"),("Virginia","VA"),("Washington","WA"),("West Virginia","WV"),("Wisconsin","WI"),
            ("Wyoming","WY"),("Puerto Rico","PR")
        };
    }
}
