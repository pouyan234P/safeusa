using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.application.Services;
using safeusa.domain.enums;

namespace safeusa.application.Feature.recallFeature.handle.Commands
{
    public class syncNhtsaEquipmentRecallsCommandHandler : IRequestHandler<syncNhtsaEquipmentRecallsCommand, baseCommandResponse>
    {
        private static readonly char[] Types = { 'C', 'T', 'E' };

        private readonly INhtsaEquipmentRecallClient _nhtsa;
        private readonly IRecallRepository _recalls;
        private readonly recallMatchingService _matching;

        public syncNhtsaEquipmentRecallsCommandHandler(INhtsaEquipmentRecallClient nhtsa, IRecallRepository recalls, recallMatchingService matching)
        {
            _nhtsa = nhtsa;
            _recalls = recalls;
            _matching = matching;
        }

        public async Task<baseCommandResponse> Handle(syncNhtsaEquipmentRecallsCommand request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(now);

            // Each type has its own first run: adding equipment later still imports 10 years of equipment recalls.
            var since = new Dictionary<char, DateOnly>();
            foreach (var t in Types)
            {
                var firstRun = !await _recalls.anyFromSource(RecallSource.NHTSA, nhtsaEquipmentRecallMapper.CategoryOf(t));
                since[t] = today.AddDays(-(firstRun ? request.FirstRunDaysBack : request.DaysBack));
            }

            var rows = await _nhtsa.GetEquipmentRecallsSince(since.Values.Min(), cancellationToken);   // a failure here is logged by the job

            int added = 0, updated = 0, matches = 0;
            var addedByType = Types.ToDictionary(t => t, _ => 0);
            var changed = new List<int>();

            foreach (var campaign in rows.GroupBy(r => r.CampaignNumber))
            {
                var lines = campaign.ToList();
                var type = lines[0].Type;
                if (!since.TryGetValue(type, out var from)) continue;
                if (!lines.Any(r => equipmentRowDates.Latest(r) >= from)) continue;   // outside this type's window

                var recall = await _recalls.getBySourceWithProducts(RecallSource.NHTSA, campaign.Key);
                if (recall is null)
                {
                    recall = nhtsaEquipmentRecallMapper.NewRecall(lines, now);
                    await _recalls.addRecall(recall);
                    added++;
                    addedByType[type]++;
                    changed.Add(recall.Id);
                    continue;
                }

                recall.LastSyncedAt = now;
                var before = recall.ContentHash;
                nhtsaEquipmentRecallMapper.Apply(recall, lines);
                if (recall.ContentHash != before)
                {
                    // New models added to the campaign; never delete old product lines, because matches may point to them.
                    foreach (var p in nhtsaEquipmentRecallMapper.Products(lines))
                        if (!recall.Products.Any(x => nhtsaEquipmentRecallMapper.SameProduct(x, p)))
                            recall.Products.Add(p);
                    recall.SourceUpdatedAt = now;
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
                Message = $"NHTSA (car seats from {since['C']:yyyy-MM-dd}, tires from {since['T']:yyyy-MM-dd}, equipment from {since['E']:yyyy-MM-dd}): "
                        + $"{added} new recall(s) ({addedByType['C']} car seat, {addedByType['T']} tire, {addedByType['E']} equipment), {updated} updated, {matches} new match(es)."
            };
        }
    }

    internal static class equipmentRowDates
    {
        // The newest of the two dates on a line: when NHTSA got the report, or when the line was added.
        public static DateOnly? Latest(nhtsaEquipmentRowDTO r) =>
            r.ReportDate is null ? r.RecordDate : r.RecordDate is null ? r.ReportDate : (r.ReportDate > r.RecordDate ? r.ReportDate : r.RecordDate);
    }
}
