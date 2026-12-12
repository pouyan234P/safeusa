namespace safeusa.application.Contracts
{
    /// <summary>One FDA food, drug or medical device recall from openFDA (food/, drug/, device/enforcement). FDA sends free text, not structured products.</summary>
    public class fdaRecallDTO
    {
        public string RecallNumber { get; set; } = "";          // "F-0123-2024"
        public string Status { get; set; } = "";                // "Ongoing", "Completed", "Terminated"
        public string Classification { get; set; } = "";        // "Class I" (most dangerous), "Class II", "Class III"
        public string ProductDescription { get; set; } = "";    // "Brand X Chicken Nuggets, 2 lb bag, UPC 0 12345 67890 5"
        public string ReasonForRecall { get; set; } = "";       // "Undeclared milk"
        public string RecallingFirm { get; set; } = "";
        public string DistributionPattern { get; set; } = "";   // "Nationwide" or "CA, NV and AZ"
        public string CodeInfo { get; set; } = "";              // lot codes, best-by dates
        public string? ProductQuantity { get; set; }
        public DateOnly? RecallInitiationDate { get; set; }
        public DateOnly? ReportDate { get; set; }
        public string RawJson { get; set; } = "";

        // The "openfda" part. FDA fills it for most drug recalls (it links the recall to the drug label), rarely for food.
        public List<string> BrandNames { get; set; } = new();     // "Tylenol"
        public List<string> GenericNames { get; set; } = new();   // "ACETAMINOPHEN"
        public List<string> PackageNdcs { get; set; } = new();    // "50580-449-01"
        public List<string> Upcs { get; set; } = new();           // "0350580449016"
        public List<string> DeviceNames { get; set; } = new();    // devices: "Pump, Infusion"
    }

    /// <summary>openFDA (api.fda.gov): food, drug and medical device recalls. Free; an API key only raises the daily limit.</summary>
    public interface IFdaRecallClient
    {
        /// <summary>Food recalls in FDA's enforcement reports from this date until today (all pages).</summary>
        Task<List<fdaRecallDTO>> GetReportedSince(DateOnly since, CancellationToken ct = default);

        /// <summary>Live search in product descriptions and company names (e.g. a brand, a product or a UPC).</summary>
        Task<List<fdaRecallDTO>> Search(string text, CancellationToken ct = default);

        /// <summary>Drug recalls (medicines) in FDA's enforcement reports from this date until today (all pages).</summary>
        Task<List<fdaRecallDTO>> GetDrugsReportedSince(DateOnly since, CancellationToken ct = default);

        /// <summary>Live drug search: brand, generic name, company, NDC or lot.</summary>
        Task<List<fdaRecallDTO>> SearchDrugs(string text, CancellationToken ct = default);

        /// <summary>Medical device recalls in FDA's enforcement reports from this date until today (all pages).</summary>
        Task<List<fdaRecallDTO>> GetDevicesReportedSince(DateOnly since, CancellationToken ct = default);

        /// <summary>Live device search: device name, company, model or catalog number.</summary>
        Task<List<fdaRecallDTO>> SearchDevices(string text, CancellationToken ct = default);
    }
}
