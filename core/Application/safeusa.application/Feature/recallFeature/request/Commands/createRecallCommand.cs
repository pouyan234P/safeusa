using MediatR;
using safeusa.application.DTO;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallFeature.request.Commands
{
    /// <summary>Admin adds a recall by hand (later the sync job uses the same command).</summary>
    public class createRecallCommand : IRequest<baseCommandResponse>
    {
        public setRecallDTO recallDTO { get; set; } = new();
    }
}
