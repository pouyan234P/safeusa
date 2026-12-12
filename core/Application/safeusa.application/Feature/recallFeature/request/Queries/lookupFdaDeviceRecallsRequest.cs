using MediatR;
using safeusa.application.Contracts;

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    /// <summary>Ask openFDA live, without saving: "is there a recall for this device / company / model number?"</summary>
    public class lookupFdaDeviceRecallsRequest : IRequest<List<fdaRecallDTO>>
    {
        public string Text { get; set; } = "";
    }
}
