using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.IRepository
{
    public interface IRecallmatchRepository: IGenericRepository<RecallMatch>
    {
        Task<bool> addRecallmatch(RecallMatch match);
    }
}
