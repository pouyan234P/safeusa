using AutoMapper;
using MediatR;
using safeusa.application.DTO;
using safeusa.application.Feature.recallMatchFeature.request.Queries;
using safeusa.application.IRepository;

namespace safeusa.application.Feature.recallMatchFeature.handle.Queries
{
    public class getMyRecallMatchesRequestHandler : IRequestHandler<getMyRecallMatchesRequest, IEnumerable<getRecallMatch>>
    {
        private readonly IRecallmatchRepository _repository;
        private readonly IMapper _mapper;

        public getMyRecallMatchesRequestHandler(IRecallmatchRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<getRecallMatch>> Handle(getMyRecallMatchesRequest request, CancellationToken cancellationToken)
        {
            var matches = await _repository.getByUser(request.UserId, request.Status);
            return _mapper.Map<IEnumerable<getRecallMatch>>(matches);
        }
    }
}
