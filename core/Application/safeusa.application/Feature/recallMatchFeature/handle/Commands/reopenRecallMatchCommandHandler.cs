using MediatR;
using safeusa.application.Exceptions;
using safeusa.application.Feature.recallMatchFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallMatchFeature.handle.Commands
{
    public class reopenRecallMatchCommandHandler : IRequestHandler<reopenRecallMatchCommand, baseCommandResponse>
    {
        private readonly IRecallmatchRepository _repository;

        public reopenRecallMatchCommandHandler(IRecallmatchRepository repository)
        {
            _repository = repository;
        }

        public async Task<baseCommandResponse> Handle(reopenRecallMatchCommand request, CancellationToken cancellationToken)
        {
            var match = await _repository.getForUser(request.PublicId, request.UserId)
                        ?? throw new NotFoundException("Recall match");

            match.Resolution = null;      // Status goes back to Open
            await _repository.save();
            return new baseCommandResponse { Success = true, publicId = match.PublicId, Message = "Reopened." };
        }
    }
}
