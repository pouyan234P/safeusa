using MediatR;
using safeusa.application.Responses;

namespace safeusa.application.Feature.itemFeature.request.Commands
{
    public class removeItemCommand : IRequest<baseCommandResponse>
    {
        public Guid PublicId { get; set; }
        public int UserId { get; set; }        // from the token
    }
}
