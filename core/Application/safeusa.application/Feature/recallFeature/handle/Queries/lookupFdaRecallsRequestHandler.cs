using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class lookupFdaRecallsRequestHandler : IRequestHandler<lookupFdaRecallsRequest, List<fdaRecallDTO>>
    {
        private readonly IFdaRecallClient _fda;

        public lookupFdaRecallsRequestHandler(IFdaRecallClient fda)
        {
            _fda = fda;
        }

        public async Task<List<fdaRecallDTO>> Handle(lookupFdaRecallsRequest request, CancellationToken cancellationToken)
        {
            var results = await _fda.Search(request.Text, cancellationToken);
            foreach (var r in results) r.RawJson = "";            // the client doesn't need the raw payload
            return results;
        }
    }
}
