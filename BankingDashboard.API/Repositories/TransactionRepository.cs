using BankingDashboard.API.Data;
using BankingDashboard.API.Interfaces;
using BankingDashboard.API.Models;
using Microsoft.EntityFrameworkCore;
using BankingDashboard.API.DTOs;

namespace BankingDashboard.API.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly BankingDbContext _context;

        public TransactionRepository(BankingDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Transaction>> GetTransactionsAsync(
            CancellationToken cancellationToken = default)
        {
            // Disable change tracking for read-only queries to reduce overhead.
            return await _context.Transactions
                .AsNoTracking()
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<Transaction?> GetTransactionByIdAsync(
            int id, CancellationToken cancellationToken = default)
        {
            return await _context.Transactions
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }

        public async Task<AccountSummaryDto> GetAccountSummaryAsync(
            CancellationToken cancellationToken = default)
        {
            // Execute the stored procedure to calculate the financial summary.
            var result = await _context.Database
                .SqlQueryRaw<AccountSummaryDto>("EXEC dbo.usp_GetAccountSummary")
                .ToListAsync(cancellationToken);

            // Return a default summary if no result is available.
            return result.FirstOrDefault() ?? new AccountSummaryDto();
        }
    }
}