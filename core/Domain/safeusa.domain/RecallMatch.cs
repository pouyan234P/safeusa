using safeusa.domain.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain
{
    public class RecallMatch
    {
        private MatchResolution? _resolution;
        private DateTime? _remindAt;

        public int Id { get; set; }
        public Guid PublicId { get; init; } = Guid.NewGuid();

        public int ItemId { get; init; }
        public Item Item { get; init; } = null!;

        public int RecallId { get; init; }
        public Recall Recall { get; init; } = null!;

        /// <summary>Which recall product line matched, if any (useful to show "matched by model NP-200").</summary>
        public int? RecallProductId { get; set; }
        public RecallProduct? RecallProduct { get; set; }

        public MatchMethod MatchedBy { get; set; }
        public bool IsConfirmed { get; set; }                  // true for VIN / exact UPC; false = "possibly affected"

        public DateTime MatchedAt { get; init; }
        public DateTime? NotifiedAt { get; set; }              // push sent; prevents duplicate alerts
        public DateTime? SeenAt { get; set; }                  // user opened it

        /// <summary>Stored so it can be indexed. Always follows Resolution; never set it directly.</summary>
        public MatchStatus Status { get; private set; } = MatchStatus.Open;

        /// <summary>
        /// null = open. Assign MatchResolution.Fixed(...) or MatchResolution.Dismissed(...) to close it,
        /// or null to reopen. Closing a match clears any pending reminder.
        /// </summary>
        public MatchResolution? Resolution
        {
            get => _resolution;
            set
            {
                _resolution = value;
                Status = value?.Status ?? MatchStatus.Open;
                if (value is not null) _remindAt = null;
            }
        }

        /// <summary>"Not yet – remind me in a week". Only allowed while the match is open.</summary>
        public DateTime? RemindAt
        {
            get => _remindAt;
            set
            {
                if (value is not null && Status != MatchStatus.Open)
                    throw new DomainException("Only an open recall can have a reminder.");
                _remindAt = value;
            }
        }

        public bool IsOpen => Status == MatchStatus.Open;
    }
}
