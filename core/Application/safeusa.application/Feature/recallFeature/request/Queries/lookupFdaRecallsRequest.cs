using MediatR;
using safeusa.application.Contracts;

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    /// <summary>Ask openFDA live, without saving: "is there a food recall for this brand / product / UPC?"</summary>
    public class lookupFdaRecallsRequest : IRequest<List<fdaRecallDTO>>
    {
        public string Text { get; set; } = "";
    }
}
