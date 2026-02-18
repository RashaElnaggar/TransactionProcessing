using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransactionProcessing.Transactions.Domain.Enums;
using TransactionProcessing.Transactions.Domain.Events;
using TransactionProcessing.Transactions.Domain.Excecptions;

namespace TransactionProcessing.Transactions.Domain.Entities
{
    public  class Transaction
    {
        private readonly List<TransactionItem> _items = new();

        public Guid Id { get; private set; }
        public TransactionStatus Status { get; private set; }

        public IReadOnlyCollection<TransactionItem> Items => _items.AsReadOnly();

        public decimal TotalAmount => _items.Sum(i => i.TotalPrice);

      

        private Transaction(Guid id)
        {
            Id = id;
            Status = TransactionStatus.Draft;
        }
        public static Transaction Create()
        {
            return new Transaction(Guid.NewGuid());
        }

        public void AddItem(TransactionItem item)
        {
            if (Status != TransactionStatus.Draft)
                throw new DomainException("Cannot add items unless transaction is in Draft status");

            _items.Add(item);
        }
        public void Submit()
        {
            if (Status != TransactionStatus.Draft)
                throw new DomainException("Only draft transactions can be submitted");

            if (!_items.Any())
                throw new DomainException("Cannot submit transaction without items");

            Status = TransactionStatus.Submitted;
            if (_items.Count == 0)
                throw new InvalidOperationException("Cannot submit transaction with no items.");

            if (Status != TransactionStatus.Draft)
                throw new InvalidOperationException("Only draft transactions can be submitted.");

            Status = TransactionStatus.Submitted;

            AddDomainEvent(new TransactionSubmitted(Id));
        }

        public void Cancel()
        {
            if (Status == TransactionStatus.Completed)
                throw new DomainException("Completed transaction cannot be cancelled");

            if (Status == TransactionStatus.Cancelled)
                throw new DomainException("Transaction is already cancelled");

            Status = TransactionStatus.Cancelled;
        }
        public void MarkCompleted()
        {
            if (Status != TransactionStatus.Submitted)
                throw new DomainException("Only submitted transactions can be completed");

            Status = TransactionStatus.Completed;
        }
        private readonly List<IDomainEvent> _domainEvents = new();

        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        private void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }
    }
}
