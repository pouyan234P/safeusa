using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.application.Services;
using safeusa.domain.enums;

namespace safeusa.application.Feature.recallFeature.handle.Commands
{
    public class syncCpscRecallsCommandHandler : IRequestHandler<syncCpscRecallsCommand, baseCommandResponse>
    {
        private readonly ICpscRecallClient _cpsc;
        private readonly IRecallRepository _recalls;
        private readonly recallMatchingService _matching;

        public syncCpscRecallsCommandHandler(ICpscRecallClient cpsc, IRecallRepository recalls, recallMatchingService matching)
        {
            _cpsc = cpsc;
            _recalls = recalls;
            _matching = matching;
        }

        public async Task<baseCommandResponse> Handle(syncCpscRecallsCommand request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var firstRun = !await _recalls.anyFromSource(RecallSource.CPSC);
            var since = DateOnly.FromDateTime(now).AddDays(-(firstRun ? request.FirstRunDaysBack : request.DaysBack));

            var results = await _cpsc.GetPublishedSince(since, cancellationToken);   // a failure here is logged by the job

            int added = 0, updated = 0, skipped = 0, matches = 0;
            var changed = new List<int>();

            foreach (var dto in results)
            {
                if (dto.RecallNumber.Length == 0 || dto.Title.Length == 0) { skipped++; continue; }

                var recall = await _recalls.getBySourceWithProducts(RecallSource.CPSC, dto.RecallNumber);
                if (recall is null)
                {
                    recall = cpscRecallMapper.NewRecall(dto, now);
                    await _recalls.addRecall(recall);
                    added++;
                    changed.Add(recall.Id);
                    continue;
                }

                recall.LastSyncedAt = now;
                var before = recall.ContentHash;
                cpscRecallMapper.Apply(recall, dto, now);
                if (recall.ContentHash != before)                    // CPSC amended it (e.g. more model numbers)
                {
                    // Add new product lines; never delete old ones, because matches may point to them.
                    foreach (var p in cpscRecallMapper.Products(dto))
                        if (!recall.Products.Any(x => x.Upc == p.Upc && x.ModelNumber == p.ModelNumber
                                                   && (p.Upc != null || p.ModelNumber != null || x.ProductDescription == p.ProductDescription)))
                            recall.Products.Add(p);
                    updated++;
                    changed.Add(recall.Id);
                }
                await _recalls.save();
            }

            foreach (var id in changed)
                matches += await _matching.MatchRecall(id);

            return new baseCommandResponse
            {
                Success = true,
                Message = $"CPSC since {since:yyyy-MM-dd}: {added} new recall(s), {updated} updated, {matches} new match(es)."
                          + (skipped > 0 ? $" {skipped} skipped (no number or title)." : "")
            };
        }
    }
}
