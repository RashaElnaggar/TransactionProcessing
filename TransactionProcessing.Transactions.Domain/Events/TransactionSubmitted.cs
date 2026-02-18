using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransactionProcessing.Transactions.Domain.Events
{
    public sealed class TransactionSubmitted : IDomainEvent
    {
        public Guid TransactionId { get; }
        public DateTime OccurredOn { get; } = DateTime.UtcNow;

        public TransactionSubmitted(Guid transactionId)
        {
            TransactionId = transactionId;
        }
    }
}
