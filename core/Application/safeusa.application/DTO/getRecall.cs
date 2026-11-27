using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.DTO
{
    public class getRecall
    {
        public int Id { get; set; }
        public int Source { get; set; }     // NHTSA, CPSC...
        public string ExternalId { get; set; } = ""; // ID from the gov site
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int? YearFrom { get; set; }
        public int? YearTo { get; set; }
        public string? Remedy { get; set; }          // "Free repair at dealer"
        public DateTime RecallDate { get; set; }
        public string SourceUrl { get; set; } = "";
    }
}
