using MediatR;
using safeusa.application.Exceptions;
using safeusa.application.Feature.authFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.domain;

namespace safeusa.application.Feature.authFeature.handles.Commands
{
    public class assignRoleCommandHandler : IRequestHandler<assignRoleCommand, baseCommandResponse>
    {
        private readonly IAuthformRepository _auth;

        public assignRoleCommandHandler(IAuthformRepository auth)
        {
            _auth = auth;
        }

        public async Task<baseCommandResponse> Handle(assignRoleCommand request, CancellationToken cancellationToken)
        {
            var dto = request.roleDTO;
            var user = await _auth.findById(dto.UserId) ?? throw new NotFoundException("User");
            if (!await _auth.roleExists(dto.RoleName))
                throw new DomainException($"Role '{dto.RoleName}' does not exist.");

            if ((await _auth.getRoles(user)).Contains(dto.RoleName, StringComparer.OrdinalIgnoreCase))
                return new baseCommandResponse { Success = true, id = user.Id, Message = $"User already has role {dto.RoleName}." };

            var errors = await _auth.addToRole(user, dto.RoleName);
            if (errors.Count > 0)
                throw new DomainException(string.Join(" ", errors));

            // The user's current token still has the old roles; the new role applies after they log in again.
            return new baseCommandResponse { Success = true, id = user.Id, Message = $"Role {dto.RoleName} added. The user must log in again." };
        }
    }
}
