using MediatR;
using safeusa.application.DTO;
using safeusa.application.Responses;

namespace safeusa.application.Feature.authFeature.request.Commands
{
    /// <summary>Admin only: give a user a role, e.g. make them "Admin".</summary>
    public class assignRoleCommand : IRequest<baseCommandResponse>
    {
        public assignRoleDTO roleDTO { get; set; } = new();
    }
}
