using MediatR;
using safeusa.application.DTO;

namespace safeusa.application.Feature.recallMatchFeature.request.Queries
{
    /// <summary>Open one match. The first time, it is marked as seen.</summary>
    public class getMyRecallMatchRequest : IRequest<getRecallMatch>
    {
        public Guid PublicId { get; set; }
        public int UserId { get; set; }            // from the token
    }
}
