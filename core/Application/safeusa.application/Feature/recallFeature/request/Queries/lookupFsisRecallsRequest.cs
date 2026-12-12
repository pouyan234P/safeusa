using MediatR;
using safeusa.application.Contracts;

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    /// <summary>Ask USDA FSIS live, without saving: "is there a meat / poultry recall for this brand, product or company?"</summary>
    public class lookupFsisRecallsRequest : IRequest<List<fsisRecallDTO>>
    {
        public string Text { get; set; } = "";
    }
}
