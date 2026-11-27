using Microsoft.EntityFrameworkCore;
using safeusa.application.IRepository;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.Persistence.Repository
{
    public class ItemRepository : genericRepository<Item>, IItemRepository
    {
        private readonly safeusaDB _dB;

        public ItemRepository(safeusaDB dB):base(dB)
        {
            _dB = dB;
        }

        public async Task<bool> addItem(Item item)
        {
            _dB.items.Add(item);
           await _dB.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<Item>> getAllbyUserID(int UserId)
        {
            var result=await _dB.items.Where(x=>x.UserId == UserId).Select(x=>x).ToListAsync();
            return result;
        }
    }
}
