using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedgerCommon.Models
{
    public class UserAccountModel
    {
        public long AccountId { get; set; }
        public long UserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
