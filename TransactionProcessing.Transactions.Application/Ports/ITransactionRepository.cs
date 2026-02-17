using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransactionProcessing.Transactions.Domain.Entities;

namespace TransactionProcessing.Transactions.Application.Ports
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);
        Task<Transaction?> GetByIdAsync(Guid transactionId, CancellationToken cancellationToken = default);
    }
}
