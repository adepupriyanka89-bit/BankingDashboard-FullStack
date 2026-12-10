using BankingDashboard.API.DTOs;
using BankingDashboard.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BankingDashboard.API.Controllers
{
    /// <summary>
    /// Provides endpoints for retrieving banking transactions
    /// and account summary information.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(
            ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        /// <summary>
        /// Retrieves all available banking transactions.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TransactionDto>>> GetTransactions(
            CancellationToken cancellationToken)
        {
            var transactions = await _transactionService
                .GetTransactionsAsync(cancellationToken);

            return Ok(transactions);
        }

        /// <summary>
        /// Retrieves a specific transaction by its unique ID.
        /// Returns 404 if the transaction does not exist.
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TransactionDto>> GetTransaction(
            int id, CancellationToken cancellationToken)
        {
            var transaction = await _transactionService
                .GetTransactionByIdAsync(id, cancellationToken);

            // Return HTTP 404 when the requested transaction is not found.
            if (transaction == null)
            {
                return NotFound();
            }

            return Ok(transaction);
        }

        /// <summary>
        /// Retrieves the account balance, total income,
        /// total expenses and transaction count.
        /// </summary>
        [HttpGet("summary")]
        public async Task<ActionResult<AccountSummaryDto>> GetAccountSummary(
            CancellationToken cancellationToken)
        {
            var summary = await _transactionService
                .GetAccountSummaryAsync(cancellationToken);

            return Ok(summary);
        }
    }
}