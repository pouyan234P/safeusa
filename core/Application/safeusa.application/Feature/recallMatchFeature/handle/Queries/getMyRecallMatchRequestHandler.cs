using AutoMapper;
using MediatR;
using safeusa.application.DTO;
using safeusa.application.Exceptions;
using safeusa.application.Feature.recallMatchFeature.request.Queries;
using safeusa.application.IRepository;

namespace safeusa.application.Feature.recallMatchFeature.handle.Queries
{
    public class getMyRecallMatchRequestHandler : IRequestHandler<getMyRecallMatchRequest, getRecallMatch>
    {
        private readonly IRecallmatchRepository _repository;
        private readonly IMapper _mapper;

        public getMyRecallMatchRequestHandler(IRecallmatchRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<getRecallMatch> Handle(getMyRecallMatchRequest request, CancellationToken cancellationToken)
        {
            var match = await _repository.getForUser(request.PublicId, request.UserId)
                        ?? throw new NotFoundException("Recall match");

            if (match.SeenAt is null)
            {
                match.SeenAt = DateTime.UtcNow;     // the user opened it
                await _repository.save();
            }
            return _mapper.Map<getRecallMatch>(match);
        }
    }
}
