using MediatR;
using safeusa.application.DTO;

namespace safeusa.application.Feature.authFeature.request.Queries
{
    public class getMeRequest : IRequest<getUserDTO>
    {
        public int UserId { get; set; }                   // from the token
    }
}
