using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedgerCommon.DTO
{
    public class UserDTO
    {

        public long UserId { get; set; }
        public string UserName { get; set; }
        public int? Age { get; set; }
        public string? Address { get; set; }
        public string? PhoneNo { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
