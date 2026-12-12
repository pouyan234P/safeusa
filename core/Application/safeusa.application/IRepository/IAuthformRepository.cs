using safeusa.application.DTO.User;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.IRepository
{
    public interface IAuthformRepository
    {
        Task<List<string>> regiseter(User user, string password, string role);
        Task<loginResultDTO> login(string email, string password);
    }
}
