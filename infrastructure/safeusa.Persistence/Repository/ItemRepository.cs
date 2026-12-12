using Microsoft.EntityFrameworkCore;
using safeusa.application.IRepository;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.Persistence.Repository
{
    public class ItemRepository : genericRepository<Item>, IItemRepository
    {
        private readonly safeusaDB _db;

        public ItemRepository(safeusaDB db) : base(db)
        {
            _db = db;
        }

        public async Task<bool> addItem(Item item)
        {
            _db.items.Add(item);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Item>> getAllbyUserID(int userId)
        {
            // Removed items are hidden by the query filter in ItemConfiguration.
            return await _db.items
                .Include(i => i.Matches)                     // for OpenRecallCount
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.AddedAt)
                .ToListAsync();
        }

        public Task<Item?> getByPublicId(Guid publicId, int userId)
        {
            return _db.items
                .Include(i => i.Matches)
                .FirstOrDefaultAsync(i => i.PublicId == publicId && i.UserId == userId);
        }

        public async Task<List<Item>> getMatchCandidates(IEnumerable<RecallProduct> products)
        {
            // A rough filter in SQL; recallMatcher makes the exact decision afterwards.
            var list = products.ToList();
            var upcs = list.Where(p => p.Upc != null).Select(p => p.Upc!).Distinct().ToList();
            var modelNumbers = list.Where(p => p.ModelNumber != null).Select(p => p.ModelNumber!).Distinct().ToList();
            var brands = list.Where(p => p.BrandNormalized != null && p.ModelNormalized != null)
                             .Select(p => p.BrandNormalized!).Distinct().ToList();
            var models = list.Where(p => p.BrandNormalized != null && p.ModelNormalized != null)
                             .Select(p => p.ModelNormalized!).Distinct().ToList();

            return await _db.items
                .Where(i => (i.Upc != null && upcs.Contains(i.Upc))
                         || (i.ModelNumber != null && modelNumbers.Contains(i.ModelNumber))
                         || (i.BrandNormalized != null && i.ModelNormalized != null
                             && brands.Contains(i.BrandNormalized) && models.Contains(i.ModelNormalized)))
                .ToListAsync();
        }

        public async Task<List<(string Brand, string Model, int Year)>> getVehicleModels()
        {
            var rows = await _db.items
                .Where(i => i.Category == ItemCategory.Vehicle
                         && i.BrandNormalized != null && i.ModelNormalized != null && i.Year != null)
                .Select(i => new { Brand = i.BrandNormalized!, Model = i.ModelNormalized!, Year = i.Year!.Value })
                .Distinct()
                .ToListAsync();
            return rows.Select(r => (r.Brand, r.Model, r.Year)).ToList();
        }

        public Task save() => _db.SaveChangesAsync();
    }
}
