namespace safeusa.application.DTO
{
    public class setRecallProductDTO
    {
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int? YearFrom { get; set; }
        public int? YearTo { get; set; }
        public string? ModelNumber { get; set; }
        public string? Upc { get; set; }
        public DateOnly? ManufacturedFrom { get; set; }
        public DateOnly? ManufacturedTo { get; set; }
        public string? LotCodes { get; set; }
        public string? ProductDescription { get; set; }
    }
}
