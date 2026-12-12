using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class lookupFdaDrugRecallsRequestHandler : IRequestHandler<lookupFdaDrugRecallsRequest, List<fdaRecallDTO>>
    {
        private readonly IFdaRecallClient _fda;

        public lookupFdaDrugRecallsRequestHandler(IFdaRecallClient fda)
        {
            _fda = fda;
        }

        public async Task<List<fdaRecallDTO>> Handle(lookupFdaDrugRecallsRequest request, CancellationToken cancellationToken)
        {
            var results = await _fda.SearchDrugs(request.Text, cancellationToken);
            foreach (var r in results) r.RawJson = "";            // the client doesn't need the raw payload
            return results;
        }
    }
}
