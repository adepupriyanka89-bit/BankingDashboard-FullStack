namespace BankingDashboard.API.DTOs
{
    public class AccountSummaryDto
    {
        public decimal AccountBalance { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public int TransactionCount { get; set; }
    }
}
