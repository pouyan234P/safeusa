using safeusa.application.IRepository;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Services
{
    /// <summary>
    /// Runs the matcher against the database and saves new matches.
    /// Used when a recall is added (check all items) and when an item is added or changed (check all recalls).
    /// </summary>
    public class recallMatchingService
    {
        private readonly IRecallRepository _recalls;
        private readonly IItemRepository _items;
        private readonly IRecallmatchRepository _matches;
        private readonly recallMatcher _matcher;

        public recallMatchingService(IRecallRepository recalls, IItemRepository items,
            IRecallmatchRepository matches, recallMatcher matcher)
        {
            _recalls = recalls;
            _items = items;
            _matches = matches;
            _matcher = matcher;
        }

        /// <summary>A new or changed recall: which of all users' items does it affect? Returns the number of new matches.</summary>
        public async Task<int> MatchRecall(int recallId)
        {
            var recall = await _recalls.getByIdWithProducts(recallId);
            if (recall is null || recall.Status == RecallStatus.Completed) return 0;

            var items = await _items.getMatchCandidates(recall.Products);
            return await SaveNewMatches(new[] { recall }, items);
        }

        /// <summary>A new or changed item: which active recalls affect it? Returns the number of new matches.</summary>
        public async Task<int> MatchItem(Item item)
        {
            var recalls = await _recalls.getMatchCandidates(item);
            return await SaveNewMatches(recalls, new[] { item });
        }

        private async Task<int> SaveNewMatches(IReadOnlyCollection<Recall> recalls, IReadOnlyCollection<Item> items)
        {
            var now = DateTime.UtcNow;
            var existing = await _matches.getExistingPairs(items.Select(i => i.Id), recalls.Select(r => r.Id));
            var newMatches = new List<RecallMatch>();

            foreach (var item in items)
            {
                foreach (var recall in recalls)
                {
                    if (existing.Contains((item.Id, recall.Id))) continue;   // one match per item per recall

                    var match = _matcher.Match(recall, item, now);
                    if (match is not null) newMatches.Add(match);
                }
                item.LastCheckedAt = now;                                     // "Last checked 2 minutes ago"
            }

            _matches.addMatches(newMatches);
            await _matches.save();
            return newMatches.Count;
        }
    }
}
