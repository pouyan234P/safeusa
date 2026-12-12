using System.Text.RegularExpressions;
using safeusa.application.Contracts;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Services
{
    /// <summary>
    /// Turns an openFDA drug recall into our Recall + RecallProducts.
    /// Medicines are matched by NDC (National Drug Code, printed on every box: "NDC 50580-449-01"),
    /// stored in ModelNumber, and by UPC. A US medicine barcode is "3" + the 10-digit NDC + a check digit,
    /// so we can build the UPC from the NDC even when FDA doesn't list it.
    /// </summary>
    public static partial class fdaDrugRecallMapper
    {
        public static Recall NewRecall(fdaRecallDTO dto, DateTime now)
        {
            var recall = new Recall
            {
                Source = RecallSource.OpenFDA,
                ExternalId = dto.RecallNumber,
                Category = RecallCategory.Drug,
                FirstSeenAt = now,
                LastSyncedAt = now
            };
            Apply(recall, dto);
            foreach (var p in Products(dto)) recall.Products.Add(p);
            return recall;
        }

        public static void Apply(Recall recall, fdaRecallDTO dto)
        {
            var name = dto.BrandNames.FirstOrDefault() ?? fdaRecallMapper.ShortProduct(dto.ProductDescription);
            recall.Title = fdaRecallMapper.Cut($"{name} recalled: {fdaRecallMapper.FirstSentence(dto.ReasonForRecall)}", 500);

            var ndcs = Ndcs(dto).Select(n => n.Written).ToList();
            var description = dto.ProductDescription;
            if (ndcs.Count > 0) description += $"\n\nNDC: {string.Join(", ", ndcs)}";
            if (!string.IsNullOrWhiteSpace(dto.CodeInfo)) description += $"\n\nLot numbers / expiry: {dto.CodeInfo}";
            recall.Description = description;

            recall.Hazard = dto.ReasonForRecall.Length > 0 ? dto.ReasonForRecall : null;
            recall.Remedy = "Stop using this medicine and return it to the pharmacy where you got it. "
                          + "If it is a prescription medicine, talk to your doctor or pharmacist first: stopping some medicines suddenly can be dangerous.";
            recall.ConsumerAction = "Check the NDC and the lot number on the box or bottle against this recall.";
            recall.ManufacturerName = dto.RecallingFirm.Length > 0 ? fdaRecallMapper.Cut(dto.RecallingFirm, 200) : null;
            recall.RiskLevel = fdaRecallMapper.Risk(dto.Classification);
            recall.Status = fdaRecallMapper.Status(dto.Status);
            recall.RecallDate = dto.RecallInitiationDate ?? dto.ReportDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
            recall.PublishedDate = dto.ReportDate;
            recall.DistributionStates = fdaRecallMapper.States(dto.DistributionPattern);
            recall.SourceUrl = fdaRecallMapper.SourcePage;
            recall.RawJson = dto.RawJson;
            recall.ContentHash = fdaRecallMapper.Hash(dto);
        }

        /// <summary>
        /// For each NDC: rows with every way to write it (as printed, 10 and 11 digits, with and without dashes)
        /// paired with its barcode in 12 and 13 digits. Plus barcodes found in the text. Nothing found: one row for display.
        /// </summary>
        public static List<RecallProduct> Products(fdaRecallDTO dto)
        {
            var description = fdaRecallMapper.Cut(dto.ProductDescription, 1000);
            var lots = string.IsNullOrWhiteSpace(dto.CodeInfo) ? null : dto.CodeInfo;
            var rows = new List<RecallProduct>();
            var usedUpcs = new HashSet<string>();
            var usedModels = new HashSet<string>();

            foreach (var ndc in Ndcs(dto))
            {
                var models = ndc.Forms().Where(usedModels.Add).ToList();
                var upcs = ndc.Upcs().Where(usedUpcs.Add).ToList();
                for (int i = 0; i < Math.Max(models.Count, upcs.Count); i++)
                    rows.Add(new RecallProduct
                    {
                        ModelNumber = i < models.Count ? models[i] : null,
                        Upc = i < upcs.Count ? upcs[i] : null,
                        ProductDescription = description,
                        LotCodes = lots
                    });
            }

            var textUpcs = fdaRecallMapper.Upcs(dto.ProductDescription, dto.CodeInfo)
                .Concat(dto.Upcs.SelectMany(UpcForms));
            foreach (var upc in textUpcs.Where(usedUpcs.Add))
                rows.Add(new RecallProduct { Upc = upc, ProductDescription = description, LotCodes = lots });

            if (rows.Count == 0)
                rows.Add(new RecallProduct { ProductDescription = description, LotCodes = lots });
            return rows;
        }

        /// <summary>NDCs from openfda.package_ndc, from "NDC ..." in the text, and dashed NDC patterns in the text.</summary>
        public static List<Ndc> Ndcs(fdaRecallDTO dto)
        {
            var found = new List<Ndc>();
            void Add(Ndc? n) { if (n != null && !found.Any(f => f.Key == n.Key)) found.Add(n); }

            foreach (var s in dto.PackageNdcs) Add(Ndc.Parse(s));
            foreach (var text in new[] { dto.ProductDescription, dto.CodeInfo })
            {
                foreach (Match m in Dashed().Matches(text ?? "")) Add(Ndc.Parse(m.Value));
                foreach (Match m in KeywordPlain().Matches(text ?? "")) Add(Ndc.Parse(m.Groups[1].Value));
            }
            return found;
        }

        private static IEnumerable<string> UpcForms(string s)
        {
            var d = new string(s.Where(char.IsDigit).ToArray());
            if (d.Length == 12) { yield return d; yield return "0" + d; }
            else if (d.Length == 13) { yield return d; if (d[0] == '0') yield return d[1..]; }
            else if (d.Length == 14) yield return d;
        }

        /// <summary>
        /// One NDC. Labels print 10 digits in three parts (4-4-2, 5-3-2 or 5-4-1); pharmacies and insurers
        /// use 11 digits (5-4-2, a zero added in front of the short part). Users may type either.
        /// </summary>
        public class Ndc
        {
            public string Written { get; init; } = "";    // as printed: "50580-449-01"
            public string? Ten { get; init; }             // "5058044901" (null if we can't know it)
            public string? TenDashed { get; init; }       // "50580-449-01"
            public string? Eleven { get; init; }          // "50580044901" (null if we can't know it)
            public string? ElevenDashed { get; init; }    // "50580-0449-01"

            public string Key => Eleven ?? Ten ?? Written;

            public IEnumerable<string> Forms() =>
                new[] { Written, TenDashed, ElevenDashed, Ten, Eleven }.Where(x => x != null).Select(x => x!).Distinct();

            /// <summary>Drug barcode: "3" + 10-digit NDC + check digit (12 digits), and the same with a leading 0 (13).</summary>
            public IEnumerable<string> Upcs()
            {
                if (Ten == null) yield break;
                var eleven = "3" + Ten;
                int sum = 0;
                for (int i = 0; i < 11; i++) sum += (eleven[i] - '0') * (i % 2 == 0 ? 3 : 1);
                var upc = eleven + ((10 - sum % 10) % 10);
                yield return upc;
                yield return "0" + upc;
            }

            public static Ndc? Parse(string s)
            {
                s = s.Trim();
                var parts = s.Split('-');
                if (parts.Length == 3 && parts.All(p => p.Length > 0 && p.All(char.IsDigit)))
                {
                    var (a, b, c) = (parts[0], parts[1], parts[2]);
                    var shape = $"{a.Length}-{b.Length}-{c.Length}";
                    string? pa = null, pb = null, pc = null;    // the 11-digit 5-4-2 parts
                    switch (shape)
                    {
                        case "4-4-2": (pa, pb, pc) = ("0" + a, b, c); break;
                        case "5-3-2": (pa, pb, pc) = (a, "0" + b, c); break;
                        case "5-4-1": (pa, pb, pc) = (a, b, "0" + c); break;
                        case "5-4-2": (pa, pb, pc) = (a, b, c); break;
                        default: return null;
                    }
                    if (shape != "5-4-2")
                        return new Ndc { Written = s, Ten = a + b + c, TenDashed = s, Eleven = pa + pb + pc, ElevenDashed = $"{pa}-{pb}-{pc}" };

                    // 11 digits given: the 10-digit form is known only if exactly one part has a padding zero.
                    var options = new List<string>();
                    if (a[0] == '0') options.Add($"{a[1..]}-{b}-{c}");
                    if (b[0] == '0') options.Add($"{a}-{b[1..]}-{c}");
                    if (c[0] == '0') options.Add($"{a}-{b}-{c[1..]}");
                    var ten = options.Count == 1 ? options[0] : null;
                    return new Ndc { Written = s, Ten = ten?.Replace("-", ""), TenDashed = ten, Eleven = a + b + c, ElevenDashed = s };
                }

                var digits = new string(s.Where(char.IsDigit).ToArray());
                if (digits.Length == 10) return new Ndc { Written = digits, Ten = digits };   // parts unknown, so no 11-digit form
                if (digits.Length == 11) return new Ndc { Written = digits, Eleven = digits };
                return null;
            }
        }

        [GeneratedRegex(@"(?<![\d\-])\d{4,5}-\d{1,4}-\d{1,2}(?![\d\-])")]
        private static partial Regex Dashed();

        [GeneratedRegex(@"\bNDCs?\s*(?:#|:|No\.?|numbers?)?\s*(\d{10,11})(?!\d)", RegexOptions.IgnoreCase)]
        private static partial Regex KeywordPlain();
    }
}
