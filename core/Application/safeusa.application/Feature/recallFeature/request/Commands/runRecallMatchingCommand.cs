using MediatR;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallFeature.request.Commands
{
    /// <summary>Check one recall against all users' items again (admin button, or after the recall changed).</summary>
    public class runRecallMatchingCommand : IRequest<baseCommandResponse>
    {
        public Guid PublicId { get; set; }
    }
}
