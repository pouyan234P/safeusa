using MediatR;
using safeusa.application.Exceptions;
using safeusa.application.Feature.authFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;

namespace safeusa.application.Feature.authFeature.handles.Commands
{
    public class changePasswordCommandHandler : IRequestHandler<changePasswordCommand, baseCommandResponse>
    {
        private readonly IAuthformRepository _auth;

        public changePasswordCommandHandler(IAuthformRepository auth)
        {
            _auth = auth;
        }

        public async Task<baseCommandResponse> Handle(changePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _auth.findById(request.UserId) ?? throw new NotFoundException("User");
            var errors = await _auth.changePassword(user, request.passwordDTO.CurrentPassword, request.passwordDTO.NewPassword);

            return errors.Count == 0
                ? new baseCommandResponse { Success = true, id = user.Id, Message = "Password changed." }
                : new baseCommandResponse { Success = false, Message = "Password not changed.", Errors = errors };
        }
    }
}
