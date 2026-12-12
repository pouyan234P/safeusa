using MediatR;
using safeusa.application.DTO;
using safeusa.application.Responses;

namespace safeusa.application.Feature.itemFeature.request.Commands
{
    public class updateItemCommand : IRequest<baseCommandResponse>
    {
        public Guid PublicId { get; set; }
        public setItemDTO itemDTO { get; set; } = new();
        public int UserId { get; set; }        // from the token
    }
}
