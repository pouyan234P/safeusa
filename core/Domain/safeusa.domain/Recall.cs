using safeusa.domain.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain
{
    public class Recall
    {
        public int Id { get; set; }
        public Guid PublicId { get; set; } = Guid.NewGuid();

        public RecallSource Source { get; set; }
        public string ExternalId { get; set; } = "";           // NHTSA campaign no., CPSC recall no., FDA recall no., FSIS no.
        public RecallCategory Category { get; set; }

        public string Title { get; set; } = "";
        public string Description { get; set; } = "";          // "The problem"
        public string? Hazard { get; set; }                    // "The risk"
        public string? Remedy { get; set; }                    // "Free repair at dealer"
        public string? ConsumerAction { get; set; }            // what the owner should do now
        public string? ManufacturerName { get; set; }

        public RiskLevel RiskLevel { get; set; } = RiskLevel.Unknown;
        public RecallStatus Status { get; set; } = RecallStatus.Active;

        public DateOnly RecallDate { get; set; }               // date the recall started
        public DateOnly? PublishedDate { get; set; }           // date the source published it, if different

        /// <summary>Two-letter state codes, e.g. "NY,NJ,PA". Null or "ALL" = nationwide. Used for food alerts.</summary>
        public string? DistributionStates { get; set; }

        public string SourceUrl { get; set; } = "";
        public string? ImageUrl { get; set; }

        // Sync bookkeeping
        public string? RawJson { get; set; }                   // original payload, so you can re-parse later
        public string? ContentHash { get; set; }               // detect amendments without diffing RawJson
        public DateTime FirstSeenAt { get; set; }
        public DateTime LastSyncedAt { get; set; }
        public DateTime? SourceUpdatedAt { get; set; }

        public ICollection<RecallProduct> Products { get; set; } = new List<RecallProduct>();
        public ICollection<RecallMatch> Matches { get; set; } = new List<RecallMatch>();
    }
}
