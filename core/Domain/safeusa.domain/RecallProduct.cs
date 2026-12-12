using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain
{
    public class RecallProduct
    {
        public int Id { get; set; }
        public int RecallId { get; set; }
        public Recall Recall { get; set; } = null!;

        private string? _brand;
        private string? _model;
        private string? _upc;
        private string? _modelNumber;

        public string? Brand                                   // as published: "Toyota"
        {
            get => _brand;
            set
            {
                _brand = Clean(value);
                BrandNormalized = TextNormalizer.Normalize(value);
            }
        }

        public string? Model                                   // as published: "Camry"
        {
            get => _model;
            set
            {
                _model = Clean(value);
                ModelNormalized = TextNormalizer.Normalize(value);
            }
        }

        // Filled in automatically by the Brand / Model setters. Used for matching.
        public string? BrandNormalized { get; private set; }
        public string? ModelNormalized { get; private set; }

        public int? YearFrom { get; set; }                     // vehicles: model years
        public int? YearTo { get; set; }

        public string? ModelNumber                             // car seats, appliances, stored as "NP-200"
        {
            get => _modelNumber;
            set => _modelNumber = TextNormalizer.Normalize(value);
        }

        public string? Upc                                     // barcode, digits only
        {
            get => _upc;
            set => _upc = Clean(value);
        }

        public DateOnly? ManufacturedFrom { get; set; }        // affected production window
        public DateOnly? ManufacturedTo { get; set; }

        public string? LotCodes { get; set; }                  // food / drugs, free text from source
        public string? ProductDescription { get; set; }        // "2 lb bags, frozen chicken nuggets"

        private static string? Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
