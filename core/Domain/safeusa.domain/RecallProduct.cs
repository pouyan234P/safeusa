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

        public string? Brand { get; set; }
        public string? Model { get; set; }
        public string? BrandNormalized { get; private set; }
        public string? ModelNormalized { get; private set; }

        public int? YearFrom { get; set; }                     // vehicles: model years
        public int? YearTo { get; set; }

        public string? ModelNumber { get; set; }               // car seats, appliances
        public string? Upc { get; set; }

        public DateOnly? ManufacturedFrom { get; set; }        // affected production window
        public DateOnly? ManufacturedTo { get; set; }

        public string? LotCodes { get; set; }                  // food / drugs, free text from source
        public string? ProductDescription { get; set; }        // "2 lb bags, frozen chicken nuggets"
    }
}
