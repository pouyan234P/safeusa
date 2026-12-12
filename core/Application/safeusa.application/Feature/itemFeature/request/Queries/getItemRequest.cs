using MediatR;
using safeusa.application.DTO;

namespace safeusa.application.Feature.itemFeature.request.Queries
{
    public class getItemRequest : IRequest<getItemDTO>
    {
        public Guid PublicId { get; set; }
        public int UserId { get; set; }        // from the token
    }
}
