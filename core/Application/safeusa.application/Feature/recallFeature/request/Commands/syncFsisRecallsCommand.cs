using MediatR;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallFeature.request.Commands
{
    /// <summary>
    /// Download USDA FSIS recalls (meat, poultry, eggs) published or changed in the last DaysBack days, save new ones,
    /// update changed ones (e.g. a recall that is closed), and match them. The first time it goes back FirstRunDaysBack days.
    /// </summary>
    public class syncFsisRecallsCommand : IRequest<baseCommandResponse>
    {
        public int DaysBack { get; set; } = 14;
        public int FirstRunDaysBack { get; set; } = 365;
    }
}
