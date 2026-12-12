using MediatR;
using safeusa.application.DTO;

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    public class getRecallRequest : IRequest<getRecall>
    {
        public Guid PublicId { get; set; }
    }
}
