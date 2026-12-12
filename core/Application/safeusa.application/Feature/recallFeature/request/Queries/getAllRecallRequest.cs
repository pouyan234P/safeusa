using MediatR;
using safeusa.application.DTO;
using safeusa.domain.enums;

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    public class getAllRecallRequest : IRequest<IEnumerable<getRecall>>
    {
        public RecallCategory? Category { get; set; }   // null = all categories
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
