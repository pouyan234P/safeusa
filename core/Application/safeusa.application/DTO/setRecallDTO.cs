using safeusa.domain.enums;

namespace safeusa.application.DTO
{
    public class setRecallDTO
    {
        public RecallSource Source { get; set; }
        public string ExternalId { get; set; } = "";
        public RecallCategory Category { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string? Hazard { get; set; }
        public string? Remedy { get; set; }
        public string? ConsumerAction { get; set; }
        public string? ManufacturerName { get; set; }
        public RiskLevel RiskLevel { get; set; } = RiskLevel.Unknown;
        public RecallStatus Status { get; set; } = RecallStatus.Active;
        public DateOnly RecallDate { get; set; }
        public DateOnly? PublishedDate { get; set; }
        public string? DistributionStates { get; set; }
        public string SourceUrl { get; set; } = "";
        public string? ImageUrl { get; set; }
        public List<setRecallProductDTO> Products { get; set; } = new();
    }
}
