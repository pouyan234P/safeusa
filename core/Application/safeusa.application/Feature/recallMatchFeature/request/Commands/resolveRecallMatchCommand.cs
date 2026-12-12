using MediatR;
using safeusa.application.DTO;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallMatchFeature.request.Commands
{
    /// <summary>"I fixed it" or "Not my item".</summary>
    public class resolveRecallMatchCommand : IRequest<baseCommandResponse>
    {
        public Guid PublicId { get; set; }
        public int UserId { get; set; }            // from the token
        public resolveRecallMatchDTO resolveDTO { get; set; } = new();
    }
}
