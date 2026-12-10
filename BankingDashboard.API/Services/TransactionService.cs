using BankingDashboard.API.DTOs;
using BankingDashboard.API.Interfaces;
using BankingDashboard.API.Models;

namespace BankingDashboard.API.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;

        public TransactionService(ITransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<TransactionDto>> GetTransactionsAsync(
            CancellationToken cancellationToken = default)
        {
            var transactions = await _repository
                .GetTransactionsAsync(cancellationToken);

            // Display the most recent transactions first.
            return transactions
                .OrderByDescending(t => t.TransactionDate)
                .Select(MapToDto)
                .ToList();
        }

        public async Task<TransactionDto?> GetTransactionByIdAsync(
            int id, CancellationToken cancellationToken = default)
        {
            var transaction = await _repository
                .GetTransactionByIdAsync(id, cancellationToken);

            return transaction == null ? null : MapToDto(transaction);
        }

        public async Task<AccountSummaryDto> GetAccountSummaryAsync(
            CancellationToken cancellationToken = default)
        {
            return await _repository.GetAccountSummaryAsync(cancellationToken);
        }

        // Map entities to DTOs to avoid exposing database models directly.
        private static TransactionDto MapToDto(Transaction transaction)
        {
            return new TransactionDto
            {
                Id = transaction.Id,
                Description = transaction.Description,
                Amount = transaction.Amount,
                Type = transaction.Type.ToString(),
                Category = transaction.Category,
                TransactionDate = transaction.TransactionDate
            };
        }
    }
}