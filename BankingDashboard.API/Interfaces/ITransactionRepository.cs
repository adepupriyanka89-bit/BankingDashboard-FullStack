using BankingDashboard.API.Models;
using BankingDashboard.API.DTOs;

namespace BankingDashboard.API.Interfaces
{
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