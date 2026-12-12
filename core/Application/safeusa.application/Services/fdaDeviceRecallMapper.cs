using System.Text.RegularExpressions;
using safeusa.application.Contracts;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Services
{
    /// <summary>
    /// Turns an openFDA medical device recall into our Recall + RecallProducts.
    /// Devices are matched by model / catalog numbers ("Model AB-100", "REF 12-345", stored in ModelNumber)
    /// and by the UDI barcode (a GTIN, "(01)00812345678901"), stored in Upc.
    /// Only text after words like "Model" or "Catalog" is read, so lot and serial numbers never become model numbers.
    /// </summary>
    public static partial class fdaDeviceRecallMapper
    {
        public static Recall NewRecall(fdaRecallDTO dto, DateTime now)
        {
            var recall = new Recall
            {
                Source = RecallSource.OpenFDA,
                ExternalId = dto.RecallNumber,
                Category = RecallCategory.MedicalDevice,
                FirstSeenAt = now,
                LastSyncedAt = now
            };
            Apply(recall, dto);
            foreach (var p in Products(dto)) recall.Products.Add(p);
            return recall;
        }

        public static void Apply(Recall recall, fdaRecallDTO dto)
        {
            var name = fdaRecallMapper.ShortProduct(dto.ProductDescription);
            recall.Title = fdaRecallMapper.Cut($"{name} recalled: {fdaRecallMapper.FirstSentence(dto.ReasonForRecall)}", 500);

            var models = ModelNumbers(dto.ProductDescription, dto.CodeInfo);
            var description = dto.ProductDescription;
            if (models.Count > 0) description += $"\n\nModel / catalog numbers: {string.Join(", ", models)}";
            if (!string.IsNullOrWhiteSpace(dto.CodeInfo)) description += $"\n\nLot / serial numbers: {dto.CodeInfo}";
            recall.Description = description;

            recall.Hazard = dto.ReasonForRecall.Length > 0 ? dto.ReasonForRecall : null;
            recall.Remedy = "Contact your doctor, clinic or the device company to find out what to do. "
                          + "Do not stop using a device that keeps you alive or healthy (for example a pump or a monitor) before you talk to your doctor.";
            recall.ConsumerAction = "Check the model or catalog number (often after \"REF\") and the lot or serial number on the device or its box.";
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

        /// <summary>One row per model/catalog number and one per barcode. Nothing found: one row for display.</summary>
        public static List<RecallProduct> Products(fdaRecallDTO dto)
        {
            var description = fdaRecallMapper.Cut(dto.ProductDescription, 1000);
            var lots = string.IsNullOrWhiteSpace(dto.CodeInfo) ? null : dto.CodeInfo;
            var rows = new List<RecallProduct>();

            foreach (var model in ModelNumbers(dto.ProductDescription, dto.CodeInfo))
                rows.Add(new RecallProduct { ModelNumber = model, ProductDescription = description, LotCodes = lots });
            foreach (var upc in Udis(dto.ProductDescription, dto.CodeInfo))
                rows.Add(new RecallProduct { Upc = upc, ProductDescription = description, LotCodes = lots });

            if (rows.Count == 0)
                rows.Add(new RecallProduct { ProductDescription = description, LotCodes = lots });
            return rows;
        }

        /// <summary>
        /// "Model Numbers: AB-100, AB-200; Lot 12345" → ["AB-100", "AB-200"]. "REF 12-3456" → ["12-3456"].
        /// Reads only the words right after a model keyword, until a lot / serial / UDI / expiry keyword or the end of the sentence.
        /// </summary>
        public static List<string> ModelNumbers(string productDescription, string codeInfo)
        {
            var result = new List<string>();
            foreach (var text in new[] { productDescription, codeInfo })
                foreach (Match m in ModelSegment().Matches(text ?? ""))
                    foreach (var model in cpscRecallMapper.ModelNumbers(m.Groups[1].Value))
                        if (!result.Contains(model) && !IsGtin(model)) result.Add(model);
            return result;
        }

        /// <summary>
        /// UDI barcodes: "(01)00812345678901", "UDI-DI: 00812345678901", "GTIN 00812345678901", "UPC 812345678901".
        /// Saves the GTIN-14 and, when it starts with zeros, the 13- and 12-digit forms found on retail labels.
        /// </summary>
        public static List<string> Udis(string productDescription, string codeInfo)
        {
            var found = new List<string>();
            foreach (var text in new[] { productDescription, codeInfo })
            {
                foreach (Match m in Ai01().Matches(text ?? "")) found.Add(m.Groups[1].Value);
                foreach (Match m in UdiKeyword().Matches(text ?? "")) found.Add(m.Groups[1].Value);
            }

            var result = new List<string>();
            void Add(string s) { if (!result.Contains(s)) result.Add(s); }
            foreach (var d in found)
            {
                Add(d);
                if (d.Length == 14 && d[0] == '0') Add(d[1..]);
                if (d.Length == 14 && d.StartsWith("00")) Add(d[2..]);
                if (d.Length == 13 && d[0] == '0') Add(d[1..]);
                if (d.Length == 13) Add("0" + d);
                if (d.Length == 12) { Add("0" + d); Add("00" + d); }
            }
            return result;
        }

        private static bool IsGtin(string s) => s.All(char.IsDigit) && s.Length >= 12;

        [GeneratedRegex(@"\b(?:Models?|Model\s*(?:No\.?|Numbers?|#)s?|Catalog(?:ue)?(?:\s*(?:No\.?|Numbers?|#))?s?|Cat\.?\s*(?:No\.?|#)|REF|Reference(?:\s*(?:No\.?|Numbers?))?|Part\s*(?:No\.?|Numbers?|#)s?|Item\s*(?:No\.?|Numbers?|#)s?)\s*[:#.]?\s*(.+?)(?=\b(?:Lots?|Lot\s*Numbers?|Serial|S/N|SN|UDI|GTIN|Exp|Expiration|Expiry|Manufactured|Distributed|Product\s+Code)\b|\(01\)|;|\.\s|\.$|$)", RegexOptions.IgnoreCase)]
        private static partial Regex ModelSegment();

        [GeneratedRegex(@"\(01\)\s*(\d{14})")]
        private static partial Regex Ai01();

        [GeneratedRegex(@"\b(?:UDI(?:-DI)?|GTIN|Device\s+Identifier|DI|UPC)\b\s*(?:codes?|numbers?|#)?\s*[:#]?\s*(\d{12,14})(?!\d)", RegexOptions.IgnoreCase)]
        private static partial Regex UdiKeyword();
    }
}
