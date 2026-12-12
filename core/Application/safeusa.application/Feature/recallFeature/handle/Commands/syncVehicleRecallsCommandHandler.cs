using System.Security.Cryptography;
using System.Text;
using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.application.Services;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Feature.recallFeature.handle.Commands
{
    public class syncVehicleRecallsCommandHandler : IRequestHandler<syncVehicleRecallsCommand, baseCommandResponse>
    {
        private readonly INhtsaRecallClient _nhtsa;
        private readonly IItemRepository _items;
        private readonly IRecallRepository _recalls;
        private readonly recallMatchingService _matching;

        public syncVehicleRecallsCommandHandler(INhtsaRecallClient nhtsa, IItemRepository items,
            IRecallRepository recalls, recallMatchingService matching)
        {
            _nhtsa = nhtsa;
            _items = items;
            _recalls = recalls;
            _matching = matching;
        }

        public async Task<baseCommandResponse> Handle(syncVehicleRecallsCommand request, CancellationToken cancellationToken)
        {
            var response = new baseCommandResponse { Success = true };
            int added = 0, updated = 0, matches = 0;
            var changedRecallIds = new HashSet<int>();
            var now = DateTime.UtcNow;

            // Only the car models our users own, not every car in the US.
            foreach (var (brand, model, year) in await _items.getVehicleModels())
            {
                List<nhtsaRecallDTO> results;
                try
                {
                    results = await _nhtsa.GetRecallsForVehicle(brand, model, year, cancellationToken);
                }
                catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
                {
                    response.Errors.Add($"{brand} {model} {year}: {e.Message}");   // one failure doesn't stop the rest
                    continue;
                }

                foreach (var dto in results.Where(r => r.CampaignNumber.Length > 0))
                {
                    bool changed = false;
                    var recall = await _recalls.getBySourceWithProducts(RecallSource.NHTSA, dto.CampaignNumber);
                    if (recall is null)
                    {
                        recall = NewRecall(dto, now);                    // includes this make/model/year as a product
                        await _recalls.addRecall(recall);
                        added++;
                        changed = true;
                    }
                    else
                    {
                        recall.LastSyncedAt = now;
                        var hash = Hash(dto);
                        if (recall.ContentHash != hash)                 // NHTSA amended the text
                        {
                            Apply(recall, dto);
                            recall.ContentHash = hash;
                            recall.SourceUpdatedAt = now;
                            updated++;
                            changed = true;
                        }

                        // One recall can cover many models: add this make/model/year if it's new for this recall.
                        if (!HasProduct(recall, dto))
                        {
                            recall.Products.Add(Product(dto));
                            changed = true;
                        }
                        await _recalls.save();
                    }

                    if (changed) changedRecallIds.Add(recall.Id);
                }
            }

            // Now check the new / changed recalls against all users' items.
            foreach (var id in changedRecallIds)
                matches += await _matching.MatchRecall(id);

            response.Message = $"{added} new recall(s), {updated} updated, {matches} new match(es).";
            return response;
        }

        private static bool HasProduct(Recall recall, nhtsaRecallDTO dto) =>
            recall.Products.Any(p => p.BrandNormalized == TextNormalizer.Normalize(dto.Make)
                                  && p.ModelNormalized == TextNormalizer.Normalize(dto.Model)
                                  && (p.YearFrom is null || p.YearFrom <= dto.ModelYear)
                                  && (p.YearTo is null || p.YearTo >= dto.ModelYear));

        private static Recall NewRecall(nhtsaRecallDTO dto, DateTime now)
        {
            var recall = new Recall
            {
                Source = RecallSource.NHTSA,
                ExternalId = dto.CampaignNumber,
                Category = RecallCategory.Vehicle,
                Status = RecallStatus.Active,
                RecallDate = dto.ReportReceivedDate ?? DateOnly.FromDateTime(now),
                SourceUrl = $"https://www.nhtsa.gov/?nhtsaId={dto.CampaignNumber}",
                RawJson = dto.RawJson,
                ContentHash = Hash(dto),
                FirstSeenAt = now,
                LastSyncedAt = now
            };
            Apply(recall, dto);
            recall.Products.Add(Product(dto));
            return recall;
        }

        private static void Apply(Recall recall, nhtsaRecallDTO dto)
        {
            recall.Title = Cut($"{dto.Make} {dto.Model}: {dto.Component}", 500);
            recall.Description = dto.Summary;
            recall.Hazard = dto.Consequence;
            recall.Remedy = dto.Remedy;
            recall.ManufacturerName = Cut(dto.Manufacturer, 200);
            recall.ConsumerAction = dto.ParkIt ? "Do not drive this vehicle until it is repaired."
                                  : dto.ParkOutside ? "Park outside and away from buildings until it is repaired."
                                  : "Contact your dealer to schedule the free repair.";
            recall.RiskLevel = RiskLevel.Serious;          // every NHTSA recall is a safety recall
            recall.RawJson = dto.RawJson;
        }

        private static RecallProduct Product(nhtsaRecallDTO dto) => new()
        {
            Brand = dto.Make,
            Model = dto.Model,
            YearFrom = dto.ModelYear,
            YearTo = dto.ModelYear,
            ProductDescription = Cut(dto.Component, 1000)
        };

        private static string Hash(nhtsaRecallDTO dto) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
                $"{dto.Component}|{dto.Summary}|{dto.Consequence}|{dto.Remedy}|{dto.ParkIt}|{dto.ParkOutside}")));

        private static string Cut(string s, int max) => s.Length <= max ? s : s[..max];
    }
}
