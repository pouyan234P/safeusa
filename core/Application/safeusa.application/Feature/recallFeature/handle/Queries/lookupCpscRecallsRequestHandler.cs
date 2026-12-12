using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class lookupCpscRecallsRequestHandler : IRequestHandler<lookupCpscRecallsRequest, List<cpscRecallDTO>>
    {
        private readonly ICpscRecallClient _cpsc;

        public lookupCpscRecallsRequestHandler(ICpscRecallClient cpsc)
        {
            _cpsc = cpsc;
        }

        public async Task<List<cpscRecallDTO>> Handle(lookupCpscRecallsRequest request, CancellationToken cancellationToken)
        {
            var results = await _cpsc.Search(request.Upc, request.Model, request.ProductName, cancellationToken);
            foreach (var r in results) r.RawJson = "";            // the client doesn't need the raw payload
            return results;
        }
    }
}
