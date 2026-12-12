using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class lookupNhtsaCampaignRequestHandler : IRequestHandler<lookupNhtsaCampaignRequest, List<nhtsaRecallDTO>>
    {
        private readonly INhtsaRecallClient _nhtsa;

        public lookupNhtsaCampaignRequestHandler(INhtsaRecallClient nhtsa)
        {
            _nhtsa = nhtsa;
        }

        public async Task<List<nhtsaRecallDTO>> Handle(lookupNhtsaCampaignRequest request, CancellationToken cancellationToken)
        {
            var results = await _nhtsa.GetCampaign(request.Number, cancellationToken);
            foreach (var r in results) r.RawJson = "";            // the client doesn't need the raw payload
            return results;
        }
    }
}
