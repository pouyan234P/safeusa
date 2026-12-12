using AutoMapper;
using MediatR;
using safeusa.application.Feature.recallFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.application.Services;
using safeusa.domain;

namespace safeusa.application.Feature.recallFeature.handle.Commands
{
    public class createRecallCommandHandler : IRequestHandler<createRecallCommand, baseCommandResponse>
    {
        private readonly IRecallRepository _repository;
        private readonly recallMatchingService _matching;
        private readonly IMapper _mapper;

        public createRecallCommandHandler(IRecallRepository repository, recallMatchingService matching, IMapper mapper)
        {
            _repository = repository;
            _matching = matching;
            _mapper = mapper;
        }

        public async Task<baseCommandResponse> Handle(createRecallCommand request, CancellationToken cancellationToken)
        {
            var dto = request.recallDTO;

            // Rule: the same recall (Source + ExternalId) is saved only once.
            if (await _repository.exists(dto.Source, dto.ExternalId.Trim()))
                throw new DomainException($"Recall {dto.Source} {dto.ExternalId} already exists.");

            var recall = _mapper.Map<Recall>(dto);          // also maps Products
            var now = DateTime.UtcNow;
            recall.ExternalId = recall.ExternalId.Trim();
            recall.FirstSeenAt = now;
            recall.LastSyncedAt = now;

            await _repository.addRecall(recall);

            // Find every user's item that this recall affects.
            var found = await _matching.MatchRecall(recall.Id);

            return new baseCommandResponse
            {
                Success = true,
                id = recall.Id,
                publicId = recall.PublicId,
                Message = $"Recall added. {found} item(s) affected."
            };
        }
    }
}
