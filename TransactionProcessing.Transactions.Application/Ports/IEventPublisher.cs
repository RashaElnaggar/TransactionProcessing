using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransactionProcessing.Transactions.Domain.Events;


namespace TransactionProcessing.Transactions.Application.Ports
{
    public interface IEventPublisher
    {
        Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
    }
}
