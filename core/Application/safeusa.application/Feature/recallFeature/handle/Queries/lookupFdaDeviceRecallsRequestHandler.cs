using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class lookupFdaDeviceRecallsRequestHandler : IRequestHandler<lookupFdaDeviceRecallsRequest, List<fdaRecallDTO>>
    {
        private readonly IFdaRecallClient _fda;

        public lookupFdaDeviceRecallsRequestHandler(IFdaRecallClient fda)
        {
            _fda = fda;
        }

        public async Task<List<fdaRecallDTO>> Handle(lookupFdaDeviceRecallsRequest request, CancellationToken cancellationToken)
        {
            var results = await _fda.SearchDevices(request.Text, cancellationToken);
            foreach (var r in results) r.RawJson = "";            // the client doesn't need the raw payload
            return results;
        }
    }
}
