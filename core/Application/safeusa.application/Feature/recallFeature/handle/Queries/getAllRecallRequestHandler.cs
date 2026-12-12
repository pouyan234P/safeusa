using AutoMapper;
using MediatR;
using safeusa.application.DTO.Recalls;
using safeusa.application.Feature.recallFeature.request.Queries;
using safeusa.application.IRepository;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class getAllRecallRequestHandler : IRequestHandler<getAllRecallRequest, IEnumerable<getRecall>>
    {
        private readonly IRecallRepository _repository;
        private readonly IMapper _mapper;

        public getAllRecallRequestHandler(IRecallRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<getRecall>> Handle(getAllRecallRequest request, CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.Page);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);
            var recalls = await _repository.getPage(request.Category, page, pageSize);
            return _mapper.Map<IEnumerable<getRecall>>(recalls);
        }
    }
}
