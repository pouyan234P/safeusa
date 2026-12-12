using AutoMapper;
using MediatR;
using safeusa.application.DTO;
using safeusa.application.Exceptions;
using safeusa.application.Feature.authFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.domain;

namespace safeusa.application.Feature.authFeature.handles.Commands
{
    public class updateMyProfileCommandHandler : IRequestHandler<updateMyProfileCommand, getUserDTO>
    {
        private readonly IAuthformRepository _auth;
        private readonly IMapper _mapper;

        public updateMyProfileCommandHandler(IAuthformRepository auth, IMapper mapper)
        {
            _auth = auth;
            _mapper = mapper;
        }

        public async Task<getUserDTO> Handle(updateMyProfileCommand request, CancellationToken cancellationToken)
        {
            var user = await _auth.findById(request.UserId) ?? throw new NotFoundException("User");

            var dto = request.userDTO;
            user.Name = dto.Name.Trim();
            user.family = dto.family.Trim();
            user.Country = dto.Country.Trim();
            user.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim();

            var errors = await _auth.update(user);
            if (errors.Count > 0)
                throw new DomainException(string.Join(" ", errors));

            var result = _mapper.Map<getUserDTO>(user);
            result.Roles = (await _auth.getRoles(user)).ToList();
            return result;
        }
    }
}
