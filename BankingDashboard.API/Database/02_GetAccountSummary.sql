USE BankingDashboardDB;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GetAccountSummary
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COALESCE(SUM(CASE WHEN Type = 'Credit'
            THEN Amount ELSE 0 END), 0) AS TotalIncome,

        COALESCE(SUM(CASE WHEN Type = 'Debit'
            THEN Amount ELSE 0 END), 0) AS TotalExpenses,

        COALESCE(SUM(CASE
            WHEN Type = 'Credit' THEN Amount
            WHEN Type = 'Debit' THEN -Amount
            ELSE 0 END), 0) AS AccountBalance,

        COUNT(*) AS TransactionCount
    FROM dbo.Transactions;
END;
GO