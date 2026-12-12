using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class lookupVehicleRecallsRequestHandler : IRequestHandler<lookupVehicleRecallsRequest, List<nhtsaRecallDTO>>
    {
        private readonly INhtsaRecallClient _nhtsa;

        public lookupVehicleRecallsRequestHandler(INhtsaRecallClient nhtsa)
        {
            _nhtsa = nhtsa;
        }

        public Task<List<nhtsaRecallDTO>> Handle(lookupVehicleRecallsRequest request, CancellationToken cancellationToken) =>
            _nhtsa.GetRecallsForVehicle(request.Make.Trim(), request.Model.Trim(), request.Year, cancellationToken);
    }
}
