using MediatR;
using safeusa.application.Contracts;

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    /// <summary>Ask NHTSA live, without saving: "does a 2021 Toyota Camry have recalls?"</summary>
    public class lookupVehicleRecallsRequest : IRequest<List<nhtsaRecallDTO>>
    {
        public string Make { get; set; } = "";
        public string Model { get; set; } = "";
        public int Year { get; set; }
    }
}
