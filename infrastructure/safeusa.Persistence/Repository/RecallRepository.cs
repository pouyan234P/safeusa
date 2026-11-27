using safeusa.application.IRepository;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.Persistence.Repository
{
    public class RecallRepository : genericRepository<Recall>, IRecallRepository
    {
        private readonly safeusaDB _db;

        public RecallRepository(safeusaDB db):base(db) 
        {
            _db = db;
        }
        public async Task<bool> addRecall(Recall myrecall)
        {
            _db.recalls.Add(myrecall);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
