namespace safeusa.application.Contracts
{
    /// <summary>One USDA FSIS recall or public health alert (meat, poultry, egg products).</summary>
    public class fsisRecallDTO
    {
        public string RecallNumber { get; set; } = "";          // "019-2024" (public health alerts often have none)
        public string Title { get; set; } = "";
        public string RecallType { get; set; } = "";            // "Active Recall", "Closed Recall", "Public Health Alert"
        public string Classification { get; set; } = "";        // "Class I", "Class II", "Class III", "Public Health Alert"
        public string RiskLevel { get; set; } = "";             // "High - Class I", "Low - Class II", "Marginal - Class III"
        public string Reason { get; set; } = "";                // "Product Contamination", "Unreported Allergens"
        public string ProductItems { get; set; } = "";          // free text: packages, names, dates, UPCs
        public string Summary { get; set; } = "";               // plain text (FSIS sends HTML; tags removed)
        public string States { get; set; } = "";                // "Arizona, California" or "Nationwide"
        public string Establishment { get; set; } = "";         // company / plant name
        public bool? Active { get; set; }
        public DateOnly? RecallDate { get; set; }
        public DateOnly? ClosedDate { get; set; }
        public DateOnly? LastModified { get; set; }
        public string Language { get; set; } = "";              // "English" / "Spanish"
        public string RawJson { get; set; } = "";
    }

    /// <summary>USDA FSIS recall API (www.fsis.usda.gov/fsis/api/recall/v/1). Free, no key. It returns every recall at once.</summary>
    public interface IFsisRecallClient
    {
        /// <summary>English recalls published or changed from this date until today.</summary>
        Task<List<fsisRecallDTO>> GetChangedSince(DateOnly since, CancellationToken ct = default);

        /// <summary>Recalls whose title, products or company contain this text (the API has no search, so we filter).</summary>
        Task<List<fsisRecallDTO>> Search(string text, CancellationToken ct = default);
    }
}
