using safeusa.domain.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain
{
    public sealed class MatchResolution
    {
        public const int MaxNoteLength = 500;

        public MatchStatus Status { get; private init; }       // Fixed or Dismissed, never Open
        public DateTime ResolvedAt { get; private init; }      // when the user tapped the button (UTC)
        public DateOnly? FixedOn { get; private init; }        // date the repair was done
        public string? Note { get; private init; }             // dealer, work order number...

        private MatchResolution() { }                          // for EF

        public static MatchResolution Fixed(DateOnly fixedOn, string? note, DateTime nowUtc)
        {
            if (fixedOn > DateOnly.FromDateTime(nowUtc))
                throw new DomainException("The repair date can't be in the future.");

            var cleanNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            if (cleanNote is { Length: > MaxNoteLength })
                throw new DomainException($"The note can be at most {MaxNoteLength} characters.");

            return new MatchResolution
            {
                Status = MatchStatus.Fixed,
                FixedOn = fixedOn,
                Note = cleanNote,
                ResolvedAt = nowUtc
            };
        }

        public static MatchResolution Dismissed(DateTime nowUtc) => new()
        {
            Status = MatchStatus.Dismissed,
            ResolvedAt = nowUtc
        };
    }
}
