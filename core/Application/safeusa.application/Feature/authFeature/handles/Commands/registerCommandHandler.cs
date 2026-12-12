using AutoMapper;
using MediatR;
using safeusa.application.Contracts;
using safeusa.application.DTO;
using safeusa.application.Feature.authFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.domain;

namespace safeusa.application.Feature.authFeature.handles.Commands
{
    public class registerCommandHandler : IRequestHandler<registerCommand, loginResultDTO>
    {
        public const string DefaultRole = "Customer";

        private readonly IAuthformRepository _auth;
        private readonly ITokenService _tokens;
        private readonly IMapper _mapper;

        public registerCommandHandler(IAuthformRepository auth, ITokenService tokens, IMapper mapper)
        {
            _auth = auth;
            _tokens = tokens;
            _mapper = mapper;
        }

        public async Task<loginResultDTO> Handle(registerCommand request, CancellationToken cancellationToken)
        {
            var user = _mapper.Map<User>(request.registerDTO);
            user.Email = user.Email!.Trim();
            if (user.UserName is not null) user.UserName = user.UserName.Trim();
            if (user.Date == default) user.Date = DateTime.UtcNow;     // sign-up date when the app doesn't send one

            // Identity hashes the password, checks the password rules and that the email is not taken.
            var errors = await _auth.register(user, request.registerDTO.Password, DefaultRole);
            if (errors.Count > 0)
            {
                // Username defaults to the email, so a taken email gives two errors: keep only the email one.
                if (errors.Any(e => e.StartsWith("Email")))
                    errors.RemoveAll(e => e.StartsWith("Username") && e.Contains("already taken"));
                return loginResultDTO.Fail(errors.ToArray());
            }

            // Log the new user in right away.
            var roles = new[] { DefaultRole };
            var (token, expires) = _tokens.Create(user, roles);
            var dto = _mapper.Map<getUserDTO>(user);
            dto.Roles = roles.ToList();
            return loginResultDTO.Ok(token, expires, dto);
        }
    }
}
