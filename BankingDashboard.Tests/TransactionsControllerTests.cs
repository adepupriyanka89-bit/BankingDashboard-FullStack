using BankingDashboard.API.Controllers;
using BankingDashboard.API.DTOs;
using BankingDashboard.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BankingDashboard.Tests
{
    public class TransactionsControllerTests
    {
        [Fact]
        public async Task GetTransactions_ReturnsOkWithTransactions()
        {
            // Arrange
            var transactions = new List<TransactionDto>
            {
                new TransactionDto
                {
                    Id = 1,
                    Description = "Direct Deposit",
                    Amount = 4500.00m,
                    Type = "Credit",
                    Category = "Payroll"
                }
            };

            var mockService = new Mock<ITransactionService>();

            mockService
                .Setup(service => service.GetTransactionsAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(transactions);

            var controller = new TransactionsController(mockService.Object);

            // Act
            var result = await controller.GetTransactions(
                CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var data = Assert.IsAssignableFrom<IReadOnlyList<TransactionDto>>(
                okResult.Value);

            Assert.Single(data);
            Assert.Equal(4500.00m, data[0].Amount);
        }
        [Fact]
        public async Task GetTransaction_ReturnsOk_WhenTransactionExists()
        {
            // Arrange
            var transaction = new TransactionDto
            {
                Id = 1,
                Description = "Direct Deposit",
                Amount = 4500.00m,
                Type = "Credit",
                Category = "Payroll"
            };

            var mockService = new Mock<ITransactionService>();

            mockService
                .Setup(service => service.GetTransactionByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(transaction);

            var controller = new TransactionsController(mockService.Object);

            // Act
            var result = await controller.GetTransaction(
                1, CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var data = Assert.IsType<TransactionDto>(okResult.Value);
            Assert.Equal(1, data.Id);
            Assert.Equal(4500.00m, data.Amount);
        }
        [Fact]
        public async Task GetTransaction_ReturnsNotFound_WhenTransactionDoesNotExist()
        {
            // Arrange
            var mockService = new Mock<ITransactionService>();

            mockService
                .Setup(service => service.GetTransactionByIdAsync(
                    999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((TransactionDto?)null);

            var controller = new TransactionsController(mockService.Object);

            // Act
            var result = await controller.GetTransaction(
                999, CancellationToken.None);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result.Result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }
        [Fact]
        public async Task GetAccountSummary_ReturnsOkWithSummary()
        {
            // Arrange
            var summary = new AccountSummaryDto
            {
                AccountBalance = 3508.10m,
                TotalIncome = 5345.00m,
                TotalExpenses = 1836.90m,
                TransactionCount = 10
            };

            var mockService = new Mock<ITransactionService>();

            mockService
                .Setup(service => service.GetAccountSummaryAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(summary);

            var controller = new TransactionsController(mockService.Object);

            // Act
            var result = await controller.GetAccountSummary(
                CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var data = Assert.IsType<AccountSummaryDto>(okResult.Value);

            Assert.Equal(summary.AccountBalance, data.AccountBalance);
            Assert.Equal(summary.TotalIncome, data.TotalIncome);
            Assert.Equal(summary.TotalExpenses, data.TotalExpenses);
            Assert.Equal(summary.TransactionCount, data.TransactionCount);
        }
    }
}