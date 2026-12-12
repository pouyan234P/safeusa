using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Services
{
    /// <summary>
    /// The matching rules, with no database: is this item affected by this recall?
    /// Strongest rule wins: UPC, then model number, then brand + model + year.
    /// </summary>
    public class recallMatcher
    {
        public RecallMatch? Match(Recall recall, Item item, DateTime nowUtc)
        {
            MatchMethod? bestMethod = null;
            RecallProduct? bestProduct = null;

            foreach (var product in recall.Products)
            {
                var method = Compare(product, item);
                if (method is not null && (bestMethod is null || method < bestMethod))
                {
                    bestMethod = method;
                    bestProduct = product;
                }
            }

            if (bestMethod is null) return null;

            return new RecallMatch
            {
                ItemId = item.Id,
                RecallId = recall.Id,
                RecallProductId = bestProduct!.Id == 0 ? null : bestProduct.Id,
                MatchedBy = bestMethod.Value,
                IsConfirmed = bestMethod != MatchMethod.MakeModelYear,   // brand + model + year = "possibly affected"
                MatchedAt = nowUtc
            };
        }

        public static MatchMethod? Compare(RecallProduct p, Item i)
        {
            // Outside the affected production window: not affected, whatever else matches.
            if (!DateFits(i.ManufactureDate, p.ManufacturedFrom, p.ManufacturedTo))
                return null;

            // 1. Barcode: the exact same product.
            if (p.Upc is not null && i.Upc is not null && Same(p.Upc, i.Upc))
                return MatchMethod.Upc;

            // 2. Model number (car seats, appliances). If both sides have a brand, it must be the same brand too.
            if (p.ModelNumber is not null && i.ModelNumber is not null && Same(p.ModelNumber, i.ModelNumber) &&
                (p.BrandNormalized is null || i.BrandNormalized is null || p.BrandNormalized == i.BrandNormalized))
                return MatchMethod.ModelNumber;

            // 3. Brand + model + year (vehicles). Only "possibly affected".
            if (p.BrandNormalized is not null && p.BrandNormalized == i.BrandNormalized &&
                p.ModelNormalized is not null && p.ModelNormalized == i.ModelNormalized &&
                YearFits(i.Year, p.YearFrom, p.YearTo))
                return MatchMethod.MakeModelYear;

            return null;
        }

        private static bool Same(string a, string b) =>
            TextNormalizer.Normalize(a) == TextNormalizer.Normalize(b);

        // Unknown year or open range counts as "fits": better to warn than to miss a recall.
        private static bool YearFits(int? year, int? from, int? to) =>
            year is null || ((from is null || year >= from) && (to is null || year <= to));

        private static bool DateFits(DateOnly? date, DateOnly? from, DateOnly? to) =>
            date is null || ((from is null || date >= from) && (to is null || date <= to));
    }
}
