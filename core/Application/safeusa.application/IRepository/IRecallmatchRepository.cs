using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.IRepository
{
    public interface IRecallmatchRepository : IGenericRepository<RecallMatch>
    {
        void addMatches(IEnumerable<RecallMatch> matches);

        /// <summary>The (ItemId, RecallId) pairs that already have a match, so the job never adds one twice.</summary>
        Task<HashSet<(int ItemId, int RecallId)>> getExistingPairs(IEnumerable<int> itemIds, IEnumerable<int> recallIds);

        /// <summary>All matches for this user's items, newest first. Status null = all.</summary>
        Task<List<RecallMatch>> getByUser(int userId, MatchStatus? status);

        /// <summary>One match, only if its item belongs to this user. Null otherwise.</summary>
        Task<RecallMatch?> getForUser(Guid publicId, int userId);

        /// <summary>Open matches never emailed yet (NotifiedAt null), with Item.User and Recall loaded.
        /// Only active users with an email address.</summary>
        Task<List<RecallMatch>> getUnnotified(int max);

        /// <summary>Open matches whose "remind me" time has come, with Item.User and Recall loaded.</summary>
        Task<List<RecallMatch>> getDueReminders(DateTime nowUtc, int max);

        Task save();
    }
}
