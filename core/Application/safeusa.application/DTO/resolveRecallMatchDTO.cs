using safeusa.domain.enums;

namespace safeusa.application.DTO
{
    // User taps "Fixed" or "Not my item".
    public class resolveRecallMatchDTO
    {
        public MatchStatus Action { get; set; }    // Fixed or Dismissed
        public DateOnly? FixedOn { get; set; }     // required when Fixed
        public string? Note { get; set; }          // max 500 characters
    }
}
