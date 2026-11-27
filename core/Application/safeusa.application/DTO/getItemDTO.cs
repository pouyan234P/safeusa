using safeusa.domain.enums;

namespace safeusa.application.DTO
{
    public class getItemDTO
    {
        public Guid PublicId { get; set; }          // expose this, not Id
        public ItemCategory Category { get; set; }
        public string Name { get; set; } = "";
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int? Year { get; set; }
        public string? Vin { get; set; }            // plain string for the client
        public string? Upc { get; set; }
        public string? ModelNumber { get; set; }
        public string? SerialNumber { get; set; }
        public DateOnly? ManufactureDate { get; set; }
        public DateTime AddedAt { get; set; }
        public DateTime? LastCheckedAt { get; set; }
        public int OpenRecallCount { get; set; }    // for the red/green badge
    }
}
