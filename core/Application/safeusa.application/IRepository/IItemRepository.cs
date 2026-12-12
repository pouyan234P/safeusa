using safeusa.domain;

namespace safeusa.application.IRepository
{
    public interface IItemRepository : IGenericRepository<Item>
    {
        Task<bool> addItem(Item item);

        /// <summary>The user's items (removed ones are hidden), with their matches for the badge.</summary>
        Task<IEnumerable<Item>> getAllbyUserID(int userId);

        /// <summary>One item, only if it belongs to this user. Null otherwise.</summary>
        Task<Item?> getByPublicId(Guid publicId, int userId);

        /// <summary>Items that could be affected by these recall products (same UPC, model number or brand + model).</summary>
        Task<List<Item>> getMatchCandidates(IEnumerable<RecallProduct> products);

        /// <summary>The different cars users own: (brand, model, year). Only these are asked from NHTSA.</summary>
        Task<List<(string Brand, string Model, int Year)>> getVehicleModels();

        Task save();
    }
}
