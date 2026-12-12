using MediatR;
using safeusa.application.DTO;

namespace safeusa.application.Feature.authFeature.request.Commands
{
    public class loginCommand : IRequest<loginResultDTO>
    {
        public userForLogingDTO loginDTO { get; set; } = new();
    }
}
