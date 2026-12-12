using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.application.Services;
using safeusa.domain.enums;

namespace safeusa.application.Feature.recallFeature.handle.Commands
{
    public class syncFdaDeviceRecallsCommandHandler : IRequestHandler<syncFdaDeviceRecallsCommand, baseCommandResponse>
    {
        private readonly IFdaRecallClient _fda;
        private readonly IRecallRepository _recalls;
        private readonly recallMatchingService _matching;

        public syncFdaDeviceRecallsCommandHandler(IFdaRecallClient fda, IRecallRepository recalls, recallMatchingService matching)
        {
            _fda = fda;
            _recalls = recalls;
            _matching = matching;
        }

        public async Task<baseCommandResponse> Handle(syncFdaDeviceRecallsCommand request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var firstRun = !await _recalls.anyFromSource(RecallSource.OpenFDA, RecallCategory.MedicalDevice);
            var since = DateOnly.FromDateTime(now).AddDays(-(firstRun ? request.FirstRunDaysBack : request.DaysBack));

            var results = await _fda.GetDevicesReportedSince(since, cancellationToken);   // a failure here is logged by the job

            int added = 0, updated = 0, skipped = 0, matches = 0, withUpc = 0;
            var changed = new List<int>();

            foreach (var dto in results)
            {
                if (dto.RecallNumber.Length == 0 || dto.ProductDescription.Length == 0) { skipped++; continue; }

                var recall = await _recalls.getBySourceWithProducts(RecallSource.OpenFDA, dto.RecallNumber);
                if (recall is null)
                {
                    recall = fdaDeviceRecallMapper.NewRecall(dto, now);
                    await _recalls.addRecall(recall);
                    added++;
                    if (recall.Products.Any(p => p.Upc != null || p.ModelNumber != null)) withUpc++;
                    changed.Add(recall.Id);
                    continue;
                }

                recall.LastSyncedAt = now;
                var before = recall.ContentHash;
                fdaDeviceRecallMapper.Apply(recall, dto);
                if (recall.ContentHash != before)
                {
                    // Add new model numbers / UDIs; never delete old product lines, because matches may point to them.
                    foreach (var p in fdaDeviceRecallMapper.Products(dto))
                        if ((p.Upc != null || p.ModelNumber != null)
                            && !recall.Products.Any(x => (p.Upc != null && x.Upc == p.Upc) || (p.ModelNumber != null && x.ModelNumber == p.ModelNumber)))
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
                Message = $"FDA devices since {since:yyyy-MM-dd}: {added} new recall(s) ({withUpc} with a model number or UDI), {updated} updated, {matches} new match(es)."
                          + (skipped > 0 ? $" {skipped} skipped (no number or description)." : "")
            };
        }
    }
}
