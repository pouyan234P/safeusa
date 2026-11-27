using Microsoft.EntityFrameworkCore;
using safeusa.application.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.Persistence.Repository
{
    public class genericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly safeusaDB _db;

        public genericRepository(safeusaDB db)
        {
            _db = db;
        }
        public async Task<T> Get(int id)
        {
            return await _db.Set<T>().FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _db.Set<T>().ToListAsync();
        }
    }
}
