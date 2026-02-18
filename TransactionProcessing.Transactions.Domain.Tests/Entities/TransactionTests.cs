using FluentAssertions;
using TransactionProcessing.Transactions.Application.UseCases.CreateTransaction;
using TransactionProcessing.Transactions.Domain.Entities;
using TransactionProcessing.Transactions.Domain.Enums;
using TransactionProcessing.Transactions.Domain.Events;
using TransactionProcessing.Transactions.Domain.Excecptions;
using TransactionProcessing.Transactions.Domain.Tests.Fakes;


namespace TransactionProcessing.Transactions.Domain.Tests.Entities
{
    public class TransactionTests
    {
        [Fact]
        public void New_transaction_should_start_in_draft_status()
        {
            // Act
            var transaction = Transaction.Create();

            // Assert
            transaction.Status.Should().Be(TransactionStatus.Draft);
        }
        [Fact]
        public void Submit_should_fail_if_transaction_has_no_items()
        {
            // Arrange
            var transaction = Transaction.Create();

            // Act
            Action act = () => transaction.Submit();

            // Assert
            act.Should()
               .Throw<DomainException>()
               .WithMessage("Cannot submit transaction without items");
        }
        [Fact]
        public void Draft_transaction_can_be_cancelled()
        {
            // Arrange
            var transaction = Transaction.Create();

            // Act
            transaction.Cancel();

            // Assert
            transaction.Status.Should().Be(TransactionStatus.Cancelled);
        }
        [Fact]
        public void Submit_Raises_TransactionSubmitted_Event()
        {

            var transaction = Transaction.Create();

            transaction.Submit();

            transaction.DomainEvents
                .OfType<TransactionSubmitted>()
                .Should()
                .ContainSingle(e => e.TransactionId == transaction.Id);
        }
        [Fact]
        public async Task CreateTransaction_Creates_And_Persists_Transaction()
        {
            var repository = new FakeTransactionRepository();
            var unitOfWork = new FakeUnitOfWork();

            var handler = new CreateTransactionHandler(repository, unitOfWork);

            var transactionId = await handler.Handle(new CreateTransactionCommand());

            transactionId.Should().NotBeEmpty();
        }

    }
}
