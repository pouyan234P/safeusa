using MediatR;
using safeusa.application.Exceptions;
using safeusa.application.Feature.recallMatchFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Feature.recallMatchFeature.handle.Commands
{
    public class resolveRecallMatchCommandHandler : IRequestHandler<resolveRecallMatchCommand, baseCommandResponse>
    {
        private readonly IRecallmatchRepository _repository;

        public resolveRecallMatchCommandHandler(IRecallmatchRepository repository)
        {
            _repository = repository;
        }

        public async Task<baseCommandResponse> Handle(resolveRecallMatchCommand request, CancellationToken cancellationToken)
        {
            var match = await _repository.getForUser(request.PublicId, request.UserId)
                        ?? throw new NotFoundException("Recall match");

            var dto = request.resolveDTO;
            var now = DateTime.UtcNow;

            // The domain checks the rules (no future repair date, note length) and clears any reminder.
            match.Resolution = dto.Action switch
            {
                MatchStatus.Fixed => MatchResolution.Fixed(dto.FixedOn!.Value, dto.Note, now),
                MatchStatus.Dismissed => MatchResolution.Dismissed(now),
                _ => throw new DomainException("Action must be Fixed or Dismissed.")
            };
            match.SeenAt ??= now;

            await _repository.save();
            return new baseCommandResponse
            {
                Success = true,
                publicId = match.PublicId,
                Message = dto.Action == MatchStatus.Fixed ? "Marked as fixed." : "Dismissed."
            };
        }
    }
}
