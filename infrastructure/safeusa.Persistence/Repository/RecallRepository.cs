using Microsoft.EntityFrameworkCore;
using safeusa.application.IRepository;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.Persistence.Repository
{
    public class RecallRepository : genericRepository<Recall>, IRecallRepository
    {
        private readonly safeusaDB _db;

        public RecallRepository(safeusaDB db) : base(db)
        {
            _db = db;
        }

        public async Task<bool> addRecall(Recall myrecall)
        {
            _db.recalls.Add(myrecall);                       // Products are saved with it
            await _db.SaveChangesAsync();
            return true;
        }

        public Task<bool> exists(RecallSource source, string externalId) =>
            _db.recalls.AnyAsync(r => r.Source == source && r.ExternalId == externalId);

        public Task<bool> anyFromSource(RecallSource source) =>
            _db.recalls.AnyAsync(r => r.Source == source);

        public Task<bool> anyFromSource(RecallSource source, RecallCategory category) =>
            _db.recalls.AnyAsync(r => r.Source == source && r.Category == category);

        public Task<Recall?> getByIdWithProducts(int id) =>
            _db.recalls.Include(r => r.Products).FirstOrDefaultAsync(r => r.Id == id);

        public Task<Recall?> getBySourceWithProducts(RecallSource source, string externalId) =>
            _db.recalls.Include(r => r.Products).FirstOrDefaultAsync(r => r.Source == source && r.ExternalId == externalId);

        public Task<Recall?> getByPublicId(Guid publicId) =>
            _db.recalls.Include(r => r.Products).FirstOrDefaultAsync(r => r.PublicId == publicId);

        public Task<List<Recall>> getPage(RecallCategory? category, int page, int pageSize)
        {
            var query = _db.recalls.AsNoTracking().Include(r => r.Products).AsQueryable();
            if (category is not null)
                query = query.Where(r => r.Category == category);

            return query
                .OrderByDescending(r => r.RecallDate).ThenByDescending(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public Task<List<Recall>> getMatchCandidates(Item item)
        {
            // A rough filter in SQL; recallMatcher makes the exact decision afterwards.
            return _db.recalls
                .Include(r => r.Products)
                .Where(r => r.Status != RecallStatus.Completed)
                .Where(r => r.Products.Any(p =>
                       (item.Upc != null && p.Upc == item.Upc)
                    || (item.ModelNumber != null && p.ModelNumber == item.ModelNumber)
                    || (item.BrandNormalized != null && p.BrandNormalized == item.BrandNormalized
                        && p.ModelNormalized == item.ModelNormalized)))
                .ToListAsync();
        }

        public Task save() => _db.SaveChangesAsync();
    }
}
