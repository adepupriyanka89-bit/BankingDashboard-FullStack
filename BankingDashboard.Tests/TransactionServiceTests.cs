using BankingDashboard.API.Interfaces;
using BankingDashboard.API.Models;
using BankingDashboard.API.Services;
using Moq;
using Xunit;
using BankingDashboard.API.DTOs;

namespace BankingDashboard.Tests
{
    public class TransactionServiceTests
    {
        [Fact]

        public async Task GetTransactionByIdAsync_ReturnsTransaction_WhenTransactionExists()
        {
            // Arrange
            var transaction = new Transaction
            {
                Id = 1,
                Description = "Direct Deposit",
                Amount = 4500.00m,
                Category = "Payroll"
            };

            var mockRepository = new Mock<ITransactionRepository>();

            mockRepository
                .Setup(repo => repo.GetTransactionByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(transaction);

            var service = new TransactionService(mockRepository.Object);

            // Act
            var result = await service.GetTransactionByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(transaction.Id, result.Id);
            Assert.Equal(transaction.Description, result.Description);
            Assert.Equal(transaction.Amount, result.Amount);
            Assert.Equal(transaction.Category, result.Category);
        }
        [Fact]
        public async Task GetTransactionByIdAsync_ReturnsNull_WhenTransactionDoesNotExist()
        {
            // Arrange: Simulate a transaction that does not exist.
            var mockRepository = new Mock<ITransactionRepository>();

            mockRepository
                .Setup(repo => repo.GetTransactionByIdAsync(
                    999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Transaction?)null);

            var service = new TransactionService(mockRepository.Object);

            // Act
            var result = await service.GetTransactionByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetTransactionsAsync_ReturnsTransactionsSortedByDate()
        {
            // Arrange: Provide transactions in an unsorted order.
            var transactions = new List<Transaction>
    {
        new Transaction
        {
            Id = 1,
            Description = "Monthly Rent",
            Amount = 1250.00m,
            Category = "Housing",
            TransactionDate = new DateTime(2026, 12, 1)
        },
        new Transaction
        {
            Id = 2,
            Description = "Merchant Refund",
            Amount = 95.00m,
            Category = "Refund",
            TransactionDate = new DateTime(2026, 12, 8)
        },
        new Transaction
        {
            Id = 3,
            Description = "Electric Bill",
            Amount = 85.50m,
            Category = "Utilities",
            TransactionDate = new DateTime(2026, 12, 3)
        }
    };

            var mockRepository = new Mock<ITransactionRepository>();

            mockRepository
                .Setup(repo => repo.GetTransactionsAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(transactions);

            var service = new TransactionService(mockRepository.Object);

            // Act
            var result = await service.GetTransactionsAsync();

            // Assert: Verify descending transaction date order.
            Assert.Equal(3, result.Count);
            Assert.Equal(new[] { 2, 3, 1 }, result.Select(t => t.Id).ToArray());
        }
        [Fact]
        public async Task GetTransactionsAsync_ReturnsEmptyList_WhenNoTransactionsExist()
        {
            // Arrange: Simulate an empty transaction history.
            var mockRepository = new Mock<ITransactionRepository>();

            mockRepository
                .Setup(repo => repo.GetTransactionsAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Transaction>());

            var service = new TransactionService(mockRepository.Object);

            // Act
            var result = await service.GetTransactionsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
        [Fact]
        public async Task GetTransactionsAsync_MapsAllTransactionProperties()
        {
            // Arrange
            var transaction = new Transaction
            {
                Id = 5,
                Description = "Monthly Salary",
                Amount = 4500.00m,
                Category = "Payroll",
                TransactionDate = new DateTime(2026, 12, 1)
            };

            var mockRepository = new Mock<ITransactionRepository>();

            mockRepository
                .Setup(repo => repo.GetTransactionsAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Transaction> { transaction });

            var service = new TransactionService(mockRepository.Object);

            // Act
            var result = await service.GetTransactionsAsync();

            // Assert
            var dto = Assert.Single(result);

            Assert.Equal(transaction.Id, dto.Id);
            Assert.Equal(transaction.Description, dto.Description);
            Assert.Equal(transaction.Amount, dto.Amount);
            Assert.Equal(transaction.Category, dto.Category);
            Assert.Equal(transaction.Type.ToString(), dto.Type);
            Assert.Equal(transaction.TransactionDate, dto.TransactionDate);
        }
        [Fact]
        public async Task GetAccountSummaryAsync_ReturnsCorrectSummary()
        {
            // Arrange
            var expectedSummary = new AccountSummaryDto
            {
                AccountBalance = 3508.10m,
                TotalIncome = 5345.00m,
                TotalExpenses = 1836.90m,
                TransactionCount = 10
            };

            var mockRepository = new Mock<ITransactionRepository>();

            mockRepository
                .Setup(repo => repo.GetAccountSummaryAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedSummary);

            var service = new TransactionService(mockRepository.Object);

            // Act
            var result = await service.GetAccountSummaryAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedSummary.AccountBalance, result.AccountBalance);
            Assert.Equal(expectedSummary.TotalIncome, result.TotalIncome);
            Assert.Equal(expectedSummary.TotalExpenses, result.TotalExpenses);
            Assert.Equal(expectedSummary.TransactionCount, result.TransactionCount);

            mockRepository.Verify(repo => repo.GetAccountSummaryAsync(
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}