using AutoMapper;
using MediatR;
<<<<<<< HEAD
using safeusa.application.DTO.Recalls;
=======
using safeusa.application.DTO;
using safeusa.application.Exceptions;
>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779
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
