using safeusa.domain.enums;

namespace safeusa.application.DTO
{
    // Used by the matching code, not by users.
    public class setRecallmatchDTO
    {
        public int ItemId { get; set; }
        public int RecallId { get; set; }
        public int? RecallProductId { get; set; }
        public MatchMethod MatchedBy { get; set; }
        public bool IsConfirmed { get; set; }
        // No Status or MatchedAt: Status follows Resolution, and the server sets MatchedAt.
    }
}
