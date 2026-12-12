using MediatR;
using safeusa.application.DTO;

namespace safeusa.application.Feature.authFeature.request.Commands
{
    public class registerCommand : IRequest<loginResultDTO>
    {
        public registerDTO registerDTO { get; set; } = new();
    }
}
