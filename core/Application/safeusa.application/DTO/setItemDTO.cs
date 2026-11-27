using safeusa.domain.enums;

namespace safeusa.application.DTO
{
    public class setItemDTO
    {
        public ItemCategory Category { get; set; }
        public string Name { get; set; } = "";
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int? Year { get; set; }
        public string? Vin { get; set; }
        public string? Upc { get; set; }
        public string? ModelNumber { get; set; }
        public string? SerialNumber { get; set; }
        public DateOnly? ManufactureDate { get; set; }
        // No UserId, PublicId or dates: the server sets those.
    }
}
