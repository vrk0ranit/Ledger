using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedgerCommon.Models
{
    public class TransactionModel
    {
        public long TransactionId { get; set; }
        public long AccountId { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public bool? IsApproved { get; set; }
        public DateTime? TransactionDate { get; set; }
    }
}
