using MediatR;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallMatchFeature.request.Commands
{
    /// <summary>Undo "fixed" / "not my item".</summary>
    public class reopenRecallMatchCommand : IRequest<baseCommandResponse>
    {
        public Guid PublicId { get; set; }
        public int UserId { get; set; }            // from the token
    }
}
