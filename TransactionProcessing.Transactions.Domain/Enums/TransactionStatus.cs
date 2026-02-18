using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransactionProcessing.Transactions.Domain.Enums
{
    public enum TransactionStatus
    {
        Draft = 1,
        Submitted = 2,
        Cancelled = 3,
        Completed = 4
    }
}
