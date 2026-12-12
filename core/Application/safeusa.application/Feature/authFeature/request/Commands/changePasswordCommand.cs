using MediatR;
using safeusa.application.DTO;
using safeusa.application.Responses;

namespace safeusa.application.Feature.authFeature.request.Commands
{
    public class changePasswordCommand : IRequest<baseCommandResponse>
    {
        public int UserId { get; set; }                   // from the token
        public changePasswordDTO passwordDTO { get; set; } = new();
    }
}
