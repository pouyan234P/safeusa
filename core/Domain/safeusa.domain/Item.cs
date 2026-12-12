using safeusa.domain.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain
{
    public class Item
    {
        public int Id { get; set; }
        private string _name = "";
        private string? _brand;
        private string? _model;
        private string? _upc;
        private string? _modelNumber;

        public Guid PublicId { get; init; } = Guid.NewGuid();  // expose this in the API, not Id

        public int UserId { get; init; }                       // owner
        public User User { get; init; } = null!;
        public ItemCategory Category { get; set; }

        public string Name                                     // "My Camry"
        {
            get => _name;
            set => _name = value?.Trim() ?? "";
        }

        public string? Brand                                   // as typed: "Toyota"
        {
            get => _brand;
            set
            {
                _brand = Clean(value);
                BrandNormalized = TextNormalizer.Normalize(value);
            }
        }

        public string? Model                                   // as typed: "Camry"
        {
            get => _model;
            set
            {
                _model = Clean(value);
                ModelNormalized = TextNormalizer.Normalize(value);
            }
        }

        public int? Year { get; set; }                         // 2021

        // Filled in automatically by the Brand / Model setters. Used for matching.
        public string? BrandNormalized { get; private set; }
        public string? ModelNormalized { get; private set; }

        public Vin? Vin { get; set; }                          // value object: always valid or null
        public string? Upc                                     // barcode, digits only
        {
            get => _upc;
            set => _upc = Clean(value);
        }

        public string? ModelNumber                             // car seats, appliances: "NP-200"
        {
            get => _modelNumber;
            set => _modelNumber = TextNormalizer.Normalize(value);   // "np-200 " -> "NP-200", so matching never depends on case
        }
        public string? SerialNumber { get; set; }
        public DateOnly? ManufactureDate { get; set; }         // from the product label

        public DateTime AddedAt { get; init; }
        public DateTime? LastCheckedAt { get; set; }           // "Last checked 2 hours ago"
        public DateTime? RemovedAt { get; set; }               // soft delete keeps match history

        public ICollection<RecallMatch> Matches { get; init; } = new List<RecallMatch>();

        public bool IsRemoved => RemovedAt.HasValue;

        private static string? Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
