using MediatR;
using safeusa.application.DTO;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallMatchFeature.request.Commands
{
    /// <summary>"Remind me later".</summary>
    public class remindRecallMatchCommand : IRequest<baseCommandResponse>
    {
        public Guid PublicId { get; set; }
        public int UserId { get; set; }            // from the token
        public remindRecallMatchDTO remindDTO { get; set; } = new();
    }
}
