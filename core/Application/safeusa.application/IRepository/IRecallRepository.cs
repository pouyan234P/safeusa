using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.IRepository
{
    public interface IRecallRepository:IGenericRepository<Recall>
    {
        Task<bool> addRecall(Recall myrecall);

    }
}
