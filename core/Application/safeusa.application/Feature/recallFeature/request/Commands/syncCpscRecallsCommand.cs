using MediatR;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallFeature.request.Commands
{
    /// <summary>
    /// Download CPSC recalls published in the last DaysBack days, save new ones, update amended ones, and match them.
    /// The first time (no CPSC recalls saved yet) it goes back FirstRunDaysBack days.
    /// </summary>
    public class syncCpscRecallsCommand : IRequest<baseCommandResponse>
    {
        public int DaysBack { get; set; } = 7;              // overlap, so a missed night is caught up
        public int FirstRunDaysBack { get; set; } = 365;
    }
}
