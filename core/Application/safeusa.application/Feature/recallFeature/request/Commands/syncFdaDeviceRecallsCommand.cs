using MediatR;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallFeature.request.Commands
{
    /// <summary>
    /// Download FDA medical device recalls from the last DaysBack days of enforcement reports, save new ones,
    /// update changed ones, and match them. The first time it goes back FirstRunDaysBack days.
    /// </summary>
    public class syncFdaDeviceRecallsCommand : IRequest<baseCommandResponse>
    {
        public int DaysBack { get; set; } = 14;             // FDA publishes its enforcement report once a week
        public int FirstRunDaysBack { get; set; } = 365;
    }
}
