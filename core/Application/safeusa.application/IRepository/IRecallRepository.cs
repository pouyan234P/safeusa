using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.IRepository
{
    public interface IRecallRepository : IGenericRepository<Recall>
    {
        Task<bool> addRecall(Recall myrecall);

        Task<bool> exists(RecallSource source, string externalId);

        /// <summary>Has anything been imported from this source yet? (decides how far back the first sync goes)</summary>
        Task<bool> anyFromSource(RecallSource source);
        Task<bool> anyFromSource(RecallSource source, RecallCategory category);   // openFDA has food AND drugs

        Task<Recall?> getByIdWithProducts(int id);
        Task<Recall?> getBySourceWithProducts(RecallSource source, string externalId);
        Task<Recall?> getByPublicId(Guid publicId);

        /// <summary>Newest first, one page at a time.</summary>
        Task<List<Recall>> getPage(RecallCategory? category, int page, int pageSize);

        /// <summary>Active recalls with a product that could match this item.</summary>
        Task<List<Recall>> getMatchCandidates(Item item);

        Task save();
    }
}
