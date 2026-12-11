using LedgerCommon.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedgerService.Interface
{
    public interface IUser
    {
        Task<Response> CreateUser(UserDTO user);
        Task<UserDTO> FindUser(int userId);
        Task<List<UserDTO>> GetAllUser();
    }
}
