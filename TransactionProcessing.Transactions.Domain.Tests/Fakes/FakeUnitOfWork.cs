using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransactionProcessing.Transactions.Application.Ports;

namespace TransactionProcessing.Transactions.Domain.Tests.Fakes
{
    public sealed class FakeUnitOfWork : IUnitOfWork
    {
        public bool IsCommitted { get; private set; }

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            IsCommitted = true;
            return Task.CompletedTask;
        }
    }
}
