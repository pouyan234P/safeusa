using System.Security.Cryptography;
using System.Text;
using safeusa.application.Contracts;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Services
{
    /// <summary>
    /// Turns the lines of one NHTSA tire / car seat / equipment campaign into one Recall with one product per brand + model.
    /// Products carry the production window, so an item with a manufacture date outside it is not matched.
    /// Matching: model number (confirmed), or brand + model name ("possibly affected": the user should check the label).
    /// </summary>
    public static class nhtsaEquipmentRecallMapper
    {
        public static Recall NewRecall(List<nhtsaEquipmentRowDTO> rows, DateTime now)
        {
            var first = rows[0];
            var recall = new Recall
            {
                Source = RecallSource.NHTSA,
                ExternalId = first.CampaignNumber,
                Category = CategoryOf(first.Type),
                Status = RecallStatus.Active,
                FirstSeenAt = now,
                LastSyncedAt = now
            };
            Apply(recall, rows);
            foreach (var p in Products(rows)) recall.Products.Add(p);
            return recall;
        }

        public static RecallCategory CategoryOf(char type) => type switch
        {
            'T' => RecallCategory.Tire,
            'C' => RecallCategory.CarSeat,
            _ => RecallCategory.Equipment
        };

        public static void Apply(Recall recall, List<nhtsaEquipmentRowDTO> rows)
        {
            var first = rows[0];
            var isTire = first.Type == 'T';
            var isSeat = first.Type == 'C';
            var brands = rows.Select(r => r.Make).Where(m => m.Length > 0).Distinct().ToList();
            var models = rows.Select(r => r.Model).Where(m => m.Length > 0).Distinct().ToList();
            var what = isTire ? "tires" : isSeat ? "car seats" : "vehicle equipment";
            // "CHILD SEAT:BUCKLE" → "BUCKLE", "EQUIPMENT:ELECTRICAL:HEADLIGHT" → "HEADLIGHT"
            var component = first.Component.Contains(':') ? first.Component[(first.Component.LastIndexOf(':') + 1)..].Trim() : first.Component;

            recall.Title = fdaRecallMapper.Cut(
                $"{string.Join(", ", brands.Take(3))} {what}: {Title(component)}" + (models.Count > 0 ? $" ({string.Join(", ", models.Take(5))}{(models.Count > 5 ? ", ..." : "")})" : ""), 500);
            recall.Description = first.Defect + (first.Notes.Length > 0 ? $"\n\n{first.Notes}" : "");
            recall.Hazard = first.Consequence.Length > 0 ? first.Consequence : null;
            recall.Remedy = first.CorrectiveAction.Length > 0 ? first.CorrectiveAction
                          : isTire ? "The manufacturer will replace the recalled tires for free."
                          : "The manufacturer will send a free remedy (repair kit or replacement).";
            recall.ConsumerAction = isTire
                ? "Check the DOT code on the tire sidewall (the last 4 digits are the week and year it was made) and take the car to a tire dealer for a free replacement."
                : isSeat
                ? "Check the model number and the date of manufacture on the label of the car seat. Contact the manufacturer for the free remedy, and follow their advice on whether you can keep using the seat until then."
                : "Check the brand, part or model number and the date on the product or its box. Contact the manufacturer or the store for the free remedy, and stop using it if the recall says so.";
            recall.ManufacturerName = first.Manufacturer.Length > 0 ? fdaRecallMapper.Cut(first.Manufacturer, 200) : null;
            recall.RiskLevel = RiskLevel.Serious;                 // NHTSA recalls are safety recalls
            recall.RecallDate = rows.Select(r => r.ReportDate).Where(d => d != null).Min() ?? DateOnly.FromDateTime(DateTime.UtcNow);
            recall.PublishedDate = recall.RecallDate;
            recall.SourceUrl = $"https://www.nhtsa.gov/?nhtsaId={first.CampaignNumber}";
            recall.RawJson = "";
            recall.ContentHash = Hash(rows);
        }

        /// <summary>One product per line (brand, model, years, production window, part number if it looks like one).</summary>
        public static List<RecallProduct> Products(List<nhtsaEquipmentRowDTO> rows)
        {
            var list = new List<RecallProduct>();
            foreach (var r in rows)
            {
                var partNumbers = cpscRecallMapper.ModelNumbers(r.PartNumber);
                var description = fdaRecallMapper.Cut(
                    string.Join(" - ", new[] { r.Make, r.Model, r.ComponentDescription }.Where(s => s.Length > 0)), 1000);
                var baseRow = new RecallProduct
                {
                    Brand = r.Make.Length > 0 ? r.Make : null,
                    Model = r.Model.Length > 0 ? r.Model : null,
                    YearFrom = r.Year,
                    YearTo = r.Year,
                    ManufacturedFrom = r.ManufacturedFrom,
                    ManufacturedTo = r.ManufacturedTo,
                    ModelNumber = partNumbers.FirstOrDefault(),
                    ProductDescription = description
                };
                list.Add(baseRow);
                foreach (var extra in partNumbers.Skip(1))
                    list.Add(Copy(baseRow, extra));
            }
            return list
                .GroupBy(p => (p.BrandNormalized, p.ModelNormalized, p.ModelNumber, p.YearFrom, p.ManufacturedFrom, p.ManufacturedTo))
                .Select(g => g.First())
                .ToList();
        }

        public static bool SameProduct(RecallProduct a, RecallProduct b) =>
            a.BrandNormalized == b.BrandNormalized && a.ModelNormalized == b.ModelNormalized && a.ModelNumber == b.ModelNumber
            && a.YearFrom == b.YearFrom && a.ManufacturedFrom == b.ManufacturedFrom && a.ManufacturedTo == b.ManufacturedTo;

        private static RecallProduct Copy(RecallProduct p, string modelNumber) => new()
        {
            Brand = p.Brand, Model = p.Model, YearFrom = p.YearFrom, YearTo = p.YearTo,
            ManufacturedFrom = p.ManufacturedFrom, ManufacturedTo = p.ManufacturedTo,
            ModelNumber = modelNumber, ProductDescription = p.ProductDescription
        };

        // "BUCKLE" → "Buckle", "TREAD/BELT" → "Tread/belt"
        private static string Title(string s) => s.Length == 0 ? "safety defect" : char.ToUpperInvariant(s[0]) + s[1..].ToLowerInvariant();

        private static string Hash(List<nhtsaEquipmentRowDTO> rows) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n", rows
                .Select(r => $"{r.Make}|{r.Model}|{r.Year}|{r.ManufacturedFrom}|{r.ManufacturedTo}|{r.PartNumber}|{r.Defect}|{r.Consequence}|{r.CorrectiveAction}|{r.Notes}")
                .OrderBy(s => s)))));
    }
}
