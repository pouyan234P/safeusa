using AutoMapper;
using MediatR;
using safeusa.application.DTO;
using safeusa.application.Exceptions;
using safeusa.application.Feature.authFeature.request.Queries;
using safeusa.application.IRepository;

namespace safeusa.application.Feature.authFeature.handles.Queries
{
    public class getMeRequestHandler : IRequestHandler<getMeRequest, getUserDTO>
    {
        private readonly IAuthformRepository _auth;
        private readonly IMapper _mapper;

        public getMeRequestHandler(IAuthformRepository auth, IMapper mapper)
        {
            _auth = auth;
            _mapper = mapper;
        }

        public async Task<getUserDTO> Handle(getMeRequest request, CancellationToken cancellationToken)
        {
            var user = await _auth.findById(request.UserId) ?? throw new NotFoundException("User");
            var dto = _mapper.Map<getUserDTO>(user);
            dto.Roles = (await _auth.getRoles(user)).ToList();
            return dto;
        }
    }
}
