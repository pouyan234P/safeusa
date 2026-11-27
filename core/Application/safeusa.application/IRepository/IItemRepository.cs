using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.IRepository
{
    public interface IItemRepository: IGenericRepository<Item>
    {
        Task<bool> addItem(Item item);
        Task<IEnumerable<Item>> getAllbyUserID(int UserId);
    }
}
