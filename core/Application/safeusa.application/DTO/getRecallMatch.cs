using safeusa.domain.enums;

namespace safeusa.application.DTO
{
    public class getRecallMatch
    {
        public Guid PublicId { get; set; }
        public Guid ItemPublicId { get; set; }
        public string ItemName { get; set; } = "";
        public Guid RecallPublicId { get; set; }
        public string RecallTitle { get; set; } = "";
        public string? RecallHazard { get; set; }
        public string? RecallRemedy { get; set; }
        public RiskLevel RecallRiskLevel { get; set; }

        public MatchMethod MatchedBy { get; set; }
        public bool IsConfirmed { get; set; }      // false = "possibly affected"
        public MatchStatus Status { get; set; }
        public DateTime MatchedAt { get; set; }
        public DateTime? SeenAt { get; set; }
        public DateTime? RemindAt { get; set; }

        public DateTime? ResolvedAt { get; set; }
        public DateOnly? FixedOn { get; set; }
        public string? ResolutionNote { get; set; }
    }
}
