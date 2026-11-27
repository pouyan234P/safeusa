using safeusa.domain;
using safeusa.domain.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.DTO
{
    public class getItemDTO
    {
        public int Id { get; set; }
        private string _name = "";
        private string? _brand;
        private string? _model;

        public Guid PublicId { get; init; } = Guid.NewGuid();  // expose this in the API, not Id

        public int UserId { get; init; }
        public ItemCategory Category { get; set; }

        public string Name { get; set; }                                     // "My Camry"

        public string? Brand { get; set; }                                  // as typed: "Toyota"

        public string? Model { get; set; }                                  // as typed: "Camry"

        public int? Year { get; set; }                         // 2021

        // Filled in automatically by the Brand / Model setters. Used for matching.
        public string? BrandNormalized { get; private set; }
        public string? ModelNormalized { get; private set; }

        public Vin? Vin { get; set; }                          // value object: always valid or null
        public string? Upc { get; set; }                       // barcode
        public string? ModelNumber { get; set; }               // car seats, appliances: "NP-200"
        public string? SerialNumber { get; set; }
        public DateOnly? ManufactureDate { get; set; }         // from the product label

        public DateTime AddedAt { get; init; }
        public DateTime? LastCheckedAt { get; set; }           // "Last checked 2 hours ago"
        public DateTime? RemovedAt { get; set; }               // soft delete keeps match history

        public ICollection<getRecallMatch> Matches { get; init; } = new List<getRecallMatch>();

        public bool IsRemoved => RemovedAt.HasValue;

        private static string? Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
