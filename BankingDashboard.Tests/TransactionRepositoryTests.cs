using BankingDashboard.API.Data;
using BankingDashboard.API.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BankingDashboard.API.Models;

namespace BankingDashboard.Tests
{
    [Trait("Category", "Integration")]
    public class TransactionRepositoryTests
    {
        // Use a separate database to isolate integration tests.
        private const string ConnectionString =
            "Server=localhost;Database=BankingDashboardTestDB;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        private static BankingDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<BankingDbContext>()
                .UseSqlServer(ConnectionString)
                .Options;

            return new BankingDbContext(options);
        }

        [Fact]
        public async Task GetTransactionsAsync_ReturnsEmptyList_WhenDatabaseIsEmpty()
        {
            // Arrange
            await using var context = CreateDbContext();
            var repository = new TransactionRepository(context);

            // Act
            var result = await repository.GetTransactionsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
        [Fact]
        public async Task GetTransactionByIdAsync_ReturnsTransaction_WhenTransactionExists()
        {
            // Arrange: Insert temporary test data.
            await using var context = CreateDbContext();
            await using var dbTransaction =
                await context.Database.BeginTransactionAsync();

            var transaction = new Transaction
            {
                Description = "Test Direct Deposit",
                Amount = 2500.00m,
                Category = "Payroll",
                TransactionDate = DateTimeOffset.UtcNow
            };

            context.Transactions.Add(transaction);
            await context.SaveChangesAsync();

            context.ChangeTracker.Clear();

            var repository = new TransactionRepository(context);

            // Act
            var result = await repository.GetTransactionByIdAsync(
                transaction.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(transaction.Id, result.Id);
            Assert.Equal(transaction.Description, result.Description);
            Assert.Equal(transaction.Amount, result.Amount);
            Assert.Equal(transaction.Category, result.Category);

            // Roll back changes to keep the test database clean.
            await dbTransaction.RollbackAsync();
        }
        [Fact]
        public async Task GetTransactionByIdAsync_ReturnsNull_WhenTransactionDoesNotExist()
        {
            // Arrange: Use a nonexistent transaction ID.
            await using var context = CreateDbContext();
            var repository = new TransactionRepository(context);

            // Act
            var result = await repository.GetTransactionByIdAsync(-1);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        public async Task GetTransactionsAsync_ReturnsTransactionsInDescendingDateOrder()
        {
            // Arrange: Insert transactions with different dates.
            await using var context = CreateDbContext();
            await using var dbTransaction =
                await context.Database.BeginTransactionAsync();

            var transactions = new List<Transaction>
    {
        new Transaction
        {
            Description = "Old Transaction",
            Amount = 100.00m,
            Category = "Shopping",
            TransactionDate = DateTimeOffset.UtcNow.AddDays(-3)
        },
        new Transaction
        {
            Description = "Latest Transaction",
            Amount = 300.00m,
            Category = "Payroll",
            TransactionDate = DateTimeOffset.UtcNow
        },
        new Transaction
        {
            Description = "Middle Transaction",
            Amount = 200.00m,
            Category = "Utilities",
            TransactionDate = DateTimeOffset.UtcNow.AddDays(-1)
        }
    };

            context.Transactions.AddRange(transactions);
            await context.SaveChangesAsync();

            context.ChangeTracker.Clear();

            var repository = new TransactionRepository(context);

            // Act
            var result = await repository.GetTransactionsAsync();

            // Assert: Verify newest transactions appear first.
            Assert.Equal(3, result.Count);
            Assert.Equal("Latest Transaction", result[0].Description);
            Assert.Equal("Middle Transaction", result[1].Description);
            Assert.Equal("Old Transaction", result[2].Description);

            await dbTransaction.RollbackAsync();
        }
        [Fact]
        public async Task GetAccountSummaryAsync_ReturnsCorrectCalculations()
        {
            // Arrange: Insert credit and debit transactions.
            await using var context = CreateDbContext();
            await using var dbTransaction =
                await context.Database.BeginTransactionAsync();

            var transactions = new List<Transaction>
    {
        new Transaction
        {
            Description = "Salary Deposit",
            Amount = 5000.00m,
            Type = Enum.Parse<TransactionType>("Credit"),
            Category = "Payroll",
            TransactionDate = DateTimeOffset.UtcNow
        },
        new Transaction
        {
            Description = "Monthly Rent",
            Amount = 1200.00m,
            Type = Enum.Parse<TransactionType>("Debit"),
            Category = "Housing",
            TransactionDate = DateTimeOffset.UtcNow
        },
        new Transaction
        {
            Description = "Grocery Purchase",
            Amount = 300.00m,
            Type = Enum.Parse<TransactionType>("Debit"),
            Category = "Groceries",
            TransactionDate = DateTimeOffset.UtcNow
        }
    };

            context.Transactions.AddRange(transactions);
            await context.SaveChangesAsync();

            var repository = new TransactionRepository(context);

            // Act: Execute the SQL Server stored procedure.
            var result = await repository.GetAccountSummaryAsync();

            // Assert: Validate all account summary calculations.
            Assert.Equal(5000.00m, result.TotalIncome);
            Assert.Equal(1500.00m, result.TotalExpenses);
            Assert.Equal(3500.00m, result.AccountBalance);
            Assert.Equal(3, result.TransactionCount);

            await dbTransaction.RollbackAsync();
        }
        [Fact]
        public async Task GetAccountSummaryAsync_ReturnsZero_WhenDatabaseIsEmpty()
        {
            // Arrange: Use the empty test database.
            await using var context = CreateDbContext();
            var repository = new TransactionRepository(context);

            // Act
            var result = await repository.GetAccountSummaryAsync();

            // Assert: Verify default financial summary values.
            Assert.NotNull(result);
            Assert.Equal(0.00m, result.TotalIncome);
            Assert.Equal(0.00m, result.TotalExpenses);
            Assert.Equal(0.00m, result.AccountBalance);
            Assert.Equal(0, result.TransactionCount);
        }
    }
}