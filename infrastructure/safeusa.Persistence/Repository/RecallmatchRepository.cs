using safeusa.application.IRepository;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.Persistence.Repository
{
    public class RecallmatchRepository : genericRepository<RecallMatch>, IRecallmatchRepository
    {
        private readonly safeusaDB _db;

        public RecallmatchRepository(safeusaDB db):base(db) 
        {
            _db = db;
        }
        public async Task<bool> addRecallmatch(RecallMatch match)
        {
            _db.recallMatches.Add(match);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
