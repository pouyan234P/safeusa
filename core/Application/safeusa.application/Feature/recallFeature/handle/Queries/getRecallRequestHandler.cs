using AutoMapper;
using MediatR;
using safeusa.application.DTO;
using safeusa.application.Exceptions;
using safeusa.application.Feature.recallFeature.request.Queries;
using safeusa.application.IRepository;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class getRecallRequestHandler : IRequestHandler<getRecallRequest, getRecall>
    {
        private readonly IRecallRepository _repository;
        private readonly IMapper _mapper;

        public getRecallRequestHandler(IRecallRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<getRecall> Handle(getRecallRequest request, CancellationToken cancellationToken)
        {
            var recall = await _repository.getByPublicId(request.PublicId) ?? throw new NotFoundException("Recall");
            return _mapper.Map<getRecall>(recall);
        }
    }
}
