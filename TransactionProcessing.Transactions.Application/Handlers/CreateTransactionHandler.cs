using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading.Tasks;
using TransactionProcessing.Transactions.Application.Commands;
using TransactionProcessing.Transactions.Application.Ports;
using TransactionProcessing.Transactions.Domain.Entities;

namespace TransactionProcessing.Transactions.Application.Handlers
{
    public class CreateTransactionHandler 
    {
        private readonly ITransactionRepository _repository;

        public CreateTransactionHandler(ITransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(
            CreateTransactionCommand command,
            CancellationToken cancellationToken = default)
        {
            // 1️⃣ Create domain object
            var transaction = Transaction.Create();

            // 2️⃣ Persist it
            await _repository.AddAsync(transaction, cancellationToken);

            // 3️⃣ Return identifier
            return transaction.Id;
        }
    }
}
