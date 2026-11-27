using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.api.DTO
{
    public class getItemDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int Category { get; set; }
        public string Name { get; set; } = "";       // "My Camry"
        public string? Brand { get; set; }           // "Toyota"
        public string? Model { get; set; }           // "Camry"
        public int? Year { get; set; }               // 2021
        public string? Vin { get; set; }             // cars only
        public string? Upc { get; set; }             // barcode
        public DateTime AddedAt { get; set; }=DateTime.Now;
    }
}
