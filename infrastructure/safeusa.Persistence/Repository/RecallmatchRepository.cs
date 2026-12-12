using Microsoft.EntityFrameworkCore;
using safeusa.application.IRepository;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.Persistence.Repository
{
    public class RecallmatchRepository : genericRepository<RecallMatch>, IRecallmatchRepository
    {
        private readonly safeusaDB _db;

        public RecallmatchRepository(safeusaDB db) : base(db)
        {
            _db = db;
        }

        public void addMatches(IEnumerable<RecallMatch> matches) => _db.recallMatches.AddRange(matches);

        public async Task<HashSet<(int ItemId, int RecallId)>> getExistingPairs(IEnumerable<int> itemIds, IEnumerable<int> recallIds)
        {
            var items = itemIds.Distinct().ToList();
            var recalls = recallIds.Distinct().ToList();

            var pairs = await _db.recallMatches
                .IgnoreQueryFilters()                         // matches of removed items still count
                .Where(m => items.Contains(m.ItemId) && recalls.Contains(m.RecallId))
                .Select(m => new { m.ItemId, m.RecallId })
                .ToListAsync();

            return pairs.Select(p => (p.ItemId, p.RecallId)).ToHashSet();
        }

        public Task<List<RecallMatch>> getByUser(int userId, MatchStatus? status)
        {
            var query = _db.recallMatches
                .AsNoTracking()
                .Include(m => m.Item)
                .Include(m => m.Recall)
                .Where(m => m.Item.UserId == userId);

            if (status is not null)
                query = query.Where(m => m.Status == status);

            // Most dangerous first, then newest.
            return query
                .OrderByDescending(m => m.Recall.RiskLevel)
                .ThenByDescending(m => m.MatchedAt)
                .ToListAsync();
        }

        public Task<RecallMatch?> getForUser(Guid publicId, int userId) =>
            _db.recallMatches
                .Include(m => m.Item)
                .Include(m => m.Recall)
                .FirstOrDefaultAsync(m => m.PublicId == publicId && m.Item.UserId == userId);

        public Task<List<RecallMatch>> getUnnotified(int max) =>
            ForEmail()
                .Where(m => m.Status == MatchStatus.Open && m.NotifiedAt == null)
                .OrderBy(m => m.Id)
                .Take(max)
                .ToListAsync();

        public Task<List<RecallMatch>> getDueReminders(DateTime nowUtc, int max) =>
            ForEmail()
                .Where(m => m.Status == MatchStatus.Open && m.RemindAt != null && m.RemindAt <= nowUtc)
                .OrderBy(m => m.RemindAt)
                .Take(max)
                .ToListAsync();

        // Matches of removed items are already hidden by the query filter.
        private IQueryable<RecallMatch> ForEmail() =>
            _db.recallMatches
                .Include(m => m.Item).ThenInclude(i => i.User)
                .Include(m => m.Recall)
                .Where(m => m.Item.User.CurrentStatus && m.Item.User.Email != null);

        public Task save() => _db.SaveChangesAsync();
    }
}
