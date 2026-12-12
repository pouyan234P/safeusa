using MediatR;
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallFeature.request.Commands
{
    /// <summary>
    /// Import NHTSA tire, car seat and vehicle equipment recalls reported in the last DaysBack days, update changed ones
    /// and match them. The first time for each type it goes back FirstRunDaysBack days: these products are used for many years,
    /// and the file has every recall anyway, so going far back costs nothing extra.
    /// </summary>
    public class syncNhtsaEquipmentRecallsCommand : IRequest<baseCommandResponse>
    {
        public int DaysBack { get; set; } = 14;
        public int FirstRunDaysBack { get; set; } = 3650;    // 10 years
    }
}
