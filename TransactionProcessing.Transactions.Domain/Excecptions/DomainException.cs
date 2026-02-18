using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransactionProcessing.Transactions.Domain.Excecptions
{
    public class DomainException :Exception
    {
        public DomainException(string message) : base(message)
        {
        }
    }
}
