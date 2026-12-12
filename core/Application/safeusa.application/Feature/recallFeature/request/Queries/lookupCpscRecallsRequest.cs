using MediatR;
using safeusa.application.Contracts;

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    /// <summary>Ask CPSC live, without saving: "is this barcode / model / product recalled?"</summary>
    public class lookupCpscRecallsRequest : IRequest<List<cpscRecallDTO>>
    {
        public string? Upc { get; set; }
        public string? Model { get; set; }
        public string? ProductName { get; set; }
    }
}
