
using BankingDashboard.API.DTOs;
using BankingDashboard.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BankingDashboard.API.Controllers
{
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

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TransactionDto>>> GetTransactions(
            CancellationToken cancellationToken)
        {
            var transactions = await _transactionService
                .GetTransactionsAsync(cancellationToken);

            return Ok(transactions);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TransactionDto>> GetTransaction(
            int id, CancellationToken cancellationToken)
        {
            var transaction = await _transactionService
                .GetTransactionByIdAsync(id, cancellationToken);

            if (transaction == null)
            {
                return NotFound();
            }

            return Ok(transaction);
        }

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
