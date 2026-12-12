using MediatR;
using safeusa.application.DTO;
using safeusa.domain.enums;

namespace safeusa.application.Feature.recallMatchFeature.request.Queries
{
    public class getMyRecallMatchesRequest : IRequest<IEnumerable<getRecallMatch>>
    {
        public int UserId { get; set; }            // from the token
        public MatchStatus? Status { get; set; }   // null = all
    }
}
