using MediatR;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallFeature.request.Commands
{
    /// <summary>
    /// Ask NHTSA about every car model our users own, save new recalls, and match them.
    /// Run it from the admin endpoint now; later from a nightly BackgroundService.
    /// </summary>
    public class syncVehicleRecallsCommand : IRequest<baseCommandResponse>
    {
    }
}
