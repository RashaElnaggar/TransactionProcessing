using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using TransactionProcessing.Transactions.Application.UseCases.CreateTransaction;
using TransactionProcessing.Transactions.Application.Ports;
using TransactionProcessing.Transactions.Domain.Tests.Fakes;
using Xunit;
using TransactionProcessing.Transactions.Domain.Entities;

namespace TransactionProcessing.Transactions.Domain.Tests.Fakes
{
    public sealed class FakeTransactionRepository : ITransactionRepository
    {
        public Transaction? SavedTransaction { get; private set; }

        public Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
        {
            SavedTransaction = transaction;
            return Task.CompletedTask;
        }
       

        Task<Transaction?> ITransactionRepository.GetByIdAsync(Guid transactionId, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
