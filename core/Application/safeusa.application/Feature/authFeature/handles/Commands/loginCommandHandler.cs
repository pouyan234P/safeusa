using AutoMapper;
using MediatR;
using safeusa.application.Contracts;
using safeusa.application.DTO;
using safeusa.application.Feature.authFeature.request.Commands;
using safeusa.application.IRepository;

namespace safeusa.application.Feature.authFeature.handles.Commands
{
    public class loginCommandHandler : IRequestHandler<loginCommand, loginResultDTO>
    {
        // Same message for "no such email" and "wrong password", so nobody can find out who has an account.
        private const string WrongLogin = "Email or password is incorrect.";

        private readonly IAuthformRepository _auth;
        private readonly ITokenService _tokens;
        private readonly IMapper _mapper;

        public loginCommandHandler(IAuthformRepository auth, ITokenService tokens, IMapper mapper)
        {
            _auth = auth;
            _tokens = tokens;
            _mapper = mapper;
        }

        public async Task<loginResultDTO> Handle(loginCommand request, CancellationToken cancellationToken)
        {
            var user = await _auth.findByEmail(request.loginDTO.Email.Trim());
            if (user is null)
                return loginResultDTO.Fail(WrongLogin);

            switch (await _auth.checkPassword(user, request.loginDTO.Password))
            {
                case passwordCheckResult.LockedOut:
                    return loginResultDTO.Fail("Too many failed attempts. Try again in a few minutes.");
                case passwordCheckResult.WrongPassword:
                    return loginResultDTO.Fail(WrongLogin);
            }

            // Checked after the password, so a wrong password never reveals that the account exists.
            if (!user.CurrentStatus)
                return loginResultDTO.Fail("This account is disabled.");

            var roles = await _auth.getRoles(user);
            var (token, expires) = _tokens.Create(user, roles);
            var dto = _mapper.Map<getUserDTO>(user);
            dto.Roles = roles.ToList();
            return loginResultDTO.Ok(token, expires, dto);
        }
    }
}
