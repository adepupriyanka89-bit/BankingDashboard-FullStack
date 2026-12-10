using BankingDashboard.API.Models;
using BankingDashboard.API.DTOs;

namespace BankingDashboard.API.Interfaces
{
    // Defines the data access contract for banking transactions and account summaries.
    public interface ITransactionRepository
    {
        Task<IReadOnlyList<Transaction>> GetTransactionsAsync(
            CancellationToken cancellationToken = default);

        Task<Transaction?> GetTransactionByIdAsync(
            int id, CancellationToken cancellationToken = default);

        Task<AccountSummaryDto> GetAccountSummaryAsync(
            CancellationToken cancellationToken = default);
    }
}