using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Xunit;
using System.Text.Json;
using BankingDashboard.API.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.TestHost;

namespace BankingDashboard.Tests
{
    [Trait("Category", "Integration")]
    public class ApiIntegrationTests
    {
        private const string ConnectionString =
            "Server=localhost;Database=BankingDashboardTestDB;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        private static WebApplicationFactory<Program> CreateFactory()
        {
            return new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureTestServices(services =>
                    {
                        // Remove the original database configuration.
                        services.RemoveAll<DbContextOptions<BankingDbContext>>();
                        services.RemoveAll<BankingDbContext>();

                        // Register the dedicated test database.
                        services.AddDbContext<BankingDbContext>(options =>
                        {
                            options.UseSqlServer(ConnectionString);
                        });
                    });
                });
        }
        [Fact]
        public async Task HealthEndpoint_ReturnsOk()
        {
            // Arrange
            using var factory = CreateFactory();
            using var client = factory.CreateClient();

            // Act
            var response = await client.GetAsync("/health");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
        [Fact]
        public async Task GetTransactions_ReturnsOkWithJsonResponse()
        {
            // Arrange
            using var factory = CreateFactory();
            using var client = factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/Transactions");

            // Assert: Verify HTTP status and JSON response.
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            Assert.Equal("application/json",
                response.Content.Headers.ContentType?.MediaType);

            var content = await response.Content.ReadAsStringAsync();

            using var json = JsonDocument.Parse(content);

            Assert.Equal(JsonValueKind.Array,
                json.RootElement.ValueKind);
        }
        [Fact]
        public async Task GetAccountSummary_ReturnsOkWithCorrectValues()
        {
            // Arrange
            using var factory = CreateFactory();
            using var client = factory.CreateClient();

            // Act
            var response = await client.GetAsync(
                "/api/Transactions/summary");

            // Assert: Verify successful HTTP response.
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();

            using var json = JsonDocument.Parse(content);

            var summary = json.RootElement;

            // Verify financial values for an empty test database.
            Assert.Equal(0.00m,
                summary.GetProperty("totalIncome").GetDecimal());

            Assert.Equal(0.00m,
                summary.GetProperty("totalExpenses").GetDecimal());

            Assert.Equal(0.00m,
                summary.GetProperty("accountBalance").GetDecimal());

            Assert.Equal(0,
                summary.GetProperty("transactionCount").GetInt32());
        }
        [Fact]
        public async Task GetTransactionById_ReturnsNotFound_WhenTransactionDoesNotExist()
        {
            // Arrange
            using var factory = CreateFactory();
            using var client = factory.CreateClient();

            // Act: Request a nonexistent transaction.
            var response = await client.GetAsync(
                "/api/Transactions/-1");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound,
                response.StatusCode);
        }
        [Fact]
        public async Task GetTransactionById_ReturnsNotFound_WhenIdIsInvalid()
        {
            // Arrange
            using var factory = CreateFactory();
            using var client = factory.CreateClient();

            // Act: Request an invalid transaction ID.
            var response = await client.GetAsync(
                "/api/Transactions/invalid");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound,
                response.StatusCode);
        }
    }
}