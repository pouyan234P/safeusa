using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.application.Services;
using safeusa.domain.enums;

namespace safeusa.application.Feature.recallFeature.handle.Commands
{
    public class syncFsisRecallsCommandHandler : IRequestHandler<syncFsisRecallsCommand, baseCommandResponse>
    {
        private readonly IFsisRecallClient _fsis;
        private readonly IRecallRepository _recalls;
        private readonly recallMatchingService _matching;

        public syncFsisRecallsCommandHandler(IFsisRecallClient fsis, IRecallRepository recalls, recallMatchingService matching)
        {
            _fsis = fsis;
            _recalls = recalls;
            _matching = matching;
        }

        public async Task<baseCommandResponse> Handle(syncFsisRecallsCommand request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var firstRun = !await _recalls.anyFromSource(RecallSource.USDA_FSIS);
            var since = DateOnly.FromDateTime(now).AddDays(-(firstRun ? request.FirstRunDaysBack : request.DaysBack));

            var results = await _fsis.GetChangedSince(since, cancellationToken);   // a failure here is logged by the job

            int added = 0, updated = 0, matches = 0, withUpc = 0;
            var changed = new List<int>();
            var seen = new HashSet<string>();

            foreach (var dto in results)
            {
                var externalId = fsisRecallMapper.ExternalId(dto);
                if (!seen.Add(externalId)) continue;              // the same recall twice in one download

                var recall = await _recalls.getBySourceWithProducts(RecallSource.USDA_FSIS, externalId);
                if (recall is null)
                {
                    recall = fsisRecallMapper.NewRecall(dto, now);
                    await _recalls.addRecall(recall);
                    added++;
                    if (recall.Products.Any(p => p.Upc != null)) withUpc++;
                    changed.Add(recall.Id);
                    continue;
                }

                recall.LastSyncedAt = now;
                var before = recall.ContentHash;
                fsisRecallMapper.Apply(recall, dto);
                if (recall.ContentHash != before)
                {
                    // Add new UPCs; never delete old product lines, because matches may point to them.
                    foreach (var p in fsisRecallMapper.Products(dto))
                        if (p.Upc != null && !recall.Products.Any(x => x.Upc == p.Upc))
                            recall.Products.Add(p);
                    updated++;
                    changed.Add(recall.Id);
                }
                await _recalls.save();
            }

            foreach (var id in changed)
                matches += await _matching.MatchRecall(id);        // skips recalls that are Completed

            return new baseCommandResponse
            {
                Success = true,
                Message = $"USDA FSIS since {since:yyyy-MM-dd}: {added} new recall(s) ({withUpc} with a UPC), {updated} updated, {matches} new match(es)."
            };
        }
    }
}
