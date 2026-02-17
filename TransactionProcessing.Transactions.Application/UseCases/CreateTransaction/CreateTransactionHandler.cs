using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TransactionProcessing.Transactions.Application.Ports;
using TransactionProcessing.Transactions.Domain.Entities;

namespace TransactionProcessing.Transactions.Application.UseCases.CreateTransaction
{
    public sealed class CreateTransactionHandler
    {
        private readonly ITransactionRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateTransactionHandler(
            ITransactionRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Guid> Handle(
       CreateTransactionCommand command,
       CancellationToken cancellationToken = default)
        {
            var transaction = Transaction.Create();

            await _repository.AddAsync(transaction, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return transaction.Id;
        }
    }
}
