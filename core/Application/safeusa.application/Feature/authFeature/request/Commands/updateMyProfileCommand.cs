using MediatR;
using safeusa.application.DTO;

namespace safeusa.application.Feature.authFeature.request.Commands
{
    public class updateMyProfileCommand : IRequest<getUserDTO>
    {
        public int UserId { get; set; }                   // from the token
        public updateUserDTO userDTO { get; set; } = new();
    }
}
