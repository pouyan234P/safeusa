using MediatR;
using safeusa.application.Exceptions;
using safeusa.application.Feature.recallMatchFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallMatchFeature.handle.Commands
{
    public class remindRecallMatchCommandHandler : IRequestHandler<remindRecallMatchCommand, baseCommandResponse>
    {
        private readonly IRecallmatchRepository _repository;

        public remindRecallMatchCommandHandler(IRecallmatchRepository repository)
        {
            _repository = repository;
        }

        public async Task<baseCommandResponse> Handle(remindRecallMatchCommand request, CancellationToken cancellationToken)
        {
            var match = await _repository.getForUser(request.PublicId, request.UserId)
                        ?? throw new NotFoundException("Recall match");

            // The domain refuses a reminder on a closed match.
            match.RemindAt = request.remindDTO.RemindAt.ToUniversalTime();
            await _repository.save();
            return new baseCommandResponse
            {
                Success = true,
                publicId = match.PublicId,
                Message = $"We'll remind you on {match.RemindAt:yyyy-MM-dd}."
            };
        }
    }
}
