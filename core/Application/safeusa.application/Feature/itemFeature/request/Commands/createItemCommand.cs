using MediatR;
using safeusa.application.DTO;
using safeusa.application.Responses;

namespace safeusa.application.Feature.itemFeature.request.Commands
{
    public class createItemCommand : IRequest<baseCommandResponse>
    {
        public setItemDTO itemDTO { get; set; } = new();
        public int UserId { get; set; }        // set from the JWT token, never from the client
    }
}
