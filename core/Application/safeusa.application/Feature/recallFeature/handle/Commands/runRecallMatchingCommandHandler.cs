using MediatR;
using safeusa.application.Exceptions;
using safeusa.application.Feature.recallFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.application.Services;

namespace safeusa.application.Feature.recallFeature.handle.Commands
{
    public class runRecallMatchingCommandHandler : IRequestHandler<runRecallMatchingCommand, baseCommandResponse>
    {
        private readonly IRecallRepository _repository;
        private readonly recallMatchingService _matching;

        public runRecallMatchingCommandHandler(IRecallRepository repository, recallMatchingService matching)
        {
            _repository = repository;
            _matching = matching;
        }

        public async Task<baseCommandResponse> Handle(runRecallMatchingCommand request, CancellationToken cancellationToken)
        {
            var recall = await _repository.getByPublicId(request.PublicId) ?? throw new NotFoundException("Recall");
            var found = await _matching.MatchRecall(recall.Id);
            return new baseCommandResponse
            {
                Success = true,
                id = recall.Id,
                publicId = recall.PublicId,
                Message = $"{found} new match(es)."
            };
        }
    }
}
