using MediatR;
using safeusa.application.Contracts;

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    /// <summary>Ask NHTSA live for one recall campaign ("24C001000"), e.g. the number in a recall letter. Nothing is saved.</summary>
    public class lookupNhtsaCampaignRequest : IRequest<List<nhtsaRecallDTO>>
    {
        public string Number { get; set; } = "";
    }
}
