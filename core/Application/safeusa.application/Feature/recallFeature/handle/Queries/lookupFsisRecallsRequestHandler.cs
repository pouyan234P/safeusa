using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class lookupFsisRecallsRequestHandler : IRequestHandler<lookupFsisRecallsRequest, List<fsisRecallDTO>>
    {
        private readonly IFsisRecallClient _fsis;

        public lookupFsisRecallsRequestHandler(IFsisRecallClient fsis)
        {
            _fsis = fsis;
        }

        public async Task<List<fsisRecallDTO>> Handle(lookupFsisRecallsRequest request, CancellationToken cancellationToken)
        {
            var results = await _fsis.Search(request.Text, cancellationToken);
            // Copies, so clearing RawJson doesn't change the cached list.
            return results.Select(r => new fsisRecallDTO
            {
                RecallNumber = r.RecallNumber, Title = r.Title, RecallType = r.RecallType, Classification = r.Classification,
                RiskLevel = r.RiskLevel, Reason = r.Reason, ProductItems = r.ProductItems, Summary = r.Summary, States = r.States,
                Establishment = r.Establishment, Active = r.Active, RecallDate = r.RecallDate, ClosedDate = r.ClosedDate,
                LastModified = r.LastModified, Language = r.Language
            }).ToList();
        }
    }
}
