using MediatR;
using safeusa.application.DTO;

namespace safeusa.application.Feature.itemFeature.request.Queries
{
    public class getAllItemRequest : IRequest<IEnumerable<getItemDTO>>
    {
        public int UserId { get; set; }        // from the token
    }
}
