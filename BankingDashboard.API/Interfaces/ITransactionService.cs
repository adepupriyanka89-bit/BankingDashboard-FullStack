using BankingDashboard.API.DTOs;

namespace BankingDashboard.API.Interfaces
{
    // Defines the service contract for transaction and account summary operations.
    public interface ITransactionService
    {
        Task<IReadOnlyList<TransactionDto>> GetTransactionsAsync(
            CancellationToken cancellationToken = default);

        Task<TransactionDto?> GetTransactionByIdAsync(
            int id, CancellationToken cancellationToken = default);

        Task<AccountSummaryDto> GetAccountSummaryAsync(
            CancellationToken cancellationToken = default);
    }
}