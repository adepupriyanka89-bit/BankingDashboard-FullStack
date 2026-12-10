USE BankingDashboardDB;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GetAccountSummary
AS
BEGIN
    SET NOCOUNT ON;

    -- Aggregate transaction amounts and return zero for empty transaction data.
    SELECT
        COALESCE(SUM(CASE WHEN Type = 'Credit'
            THEN Amount ELSE 0 END), 0) AS TotalIncome,

        COALESCE(SUM(CASE WHEN Type = 'Debit'
            THEN Amount ELSE 0 END), 0) AS TotalExpenses,

        -- Calculate the net balance by subtracting debits from credits.
        COALESCE(SUM(CASE
            WHEN Type = 'Credit' THEN Amount
            WHEN Type = 'Debit' THEN -Amount
            ELSE 0 END), 0) AS AccountBalance,

        COUNT(*) AS TransactionCount
    FROM dbo.Transactions;
END;
GO