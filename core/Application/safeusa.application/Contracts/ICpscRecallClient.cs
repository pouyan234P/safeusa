namespace safeusa.application.Contracts
{
    /// <summary>One CPSC recall (consumer products: toys, appliances, furniture, baby gear...).</summary>
    public class cpscRecallDTO
    {
        public string RecallNumber { get; set; } = "";        // "24123"
        public DateOnly? RecallDate { get; set; }
        public DateTime? LastPublishDate { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Url { get; set; } = "";
        public string? ImageUrl { get; set; }
        public string? ConsumerContact { get; set; }
        public List<string> Manufacturers { get; set; } = new();
        public List<string> Hazards { get; set; } = new();
        public List<string> Remedies { get; set; } = new();
        public List<string> RemedyOptions { get; set; } = new();
        public List<string> Upcs { get; set; } = new();
        public List<cpscProductDTO> Products { get; set; } = new();
        public string RawJson { get; set; } = "";
    }

    public class cpscProductDTO
    {
        public string Name { get; set; } = "";               // "SnugRide 35 Infant Car Seat"
        public string? Description { get; set; }
        public string? Model { get; set; }                   // free text, e.g. "Model numbers 1234567 and AB-200"
        public string? NumberOfUnits { get; set; }
    }

    /// <summary>CPSC (saferproducts.gov): consumer product recalls. Free, no API key.</summary>
    public interface ICpscRecallClient
    {
        /// <summary>Recalls published or updated since this date (new recalls and amendments).</summary>
        Task<List<cpscRecallDTO>> GetPublishedSince(DateOnly since, CancellationToken ct = default);

        /// <summary>Live search by barcode, model number or product name (at least one).</summary>
        Task<List<cpscRecallDTO>> Search(string? upc, string? model, string? productName, CancellationToken ct = default);
    }
}
