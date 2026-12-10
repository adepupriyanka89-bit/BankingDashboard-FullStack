USE BankingDashboardDB;
GO

SET NOCOUNT ON;

-- Seed demo transactions only when the table is empty
-- to prevent duplicate data when the script is rerun.
IF NOT EXISTS (SELECT 1 FROM dbo.Transactions)
BEGIN
    INSERT INTO dbo.Transactions
    (
        Description,
        Amount,
        Type,
        Category,
        TransactionDate
    )
    VALUES
        ('Direct Deposit', 4500.00, 'Credit', 'Payroll', '2026-12-01T09:00:00-06:00'),
        ('Monthly Rent', 1250.00, 'Debit', 'Housing', '2026-12-01T10:00:00-06:00'),
        ('Walmart', 145.75, 'Debit', 'Groceries', '2026-12-02T14:30:00-06:00'),
        ('Electric Bill', 85.50, 'Debit', 'Utilities', '2026-12-03T11:00:00-06:00'),
        ('Internet Service', 65.00, 'Debit', 'Utilities', '2026-12-04T08:00:00-06:00'),
        ('ACH Deposit', 750.00, 'Credit', 'Other Income', '2026-12-04T12:00:00-06:00'),
        ('Shell Gas Station', 48.25, 'Debit', 'Transportation', '2026-12-05T16:00:00-06:00'),
        ('Restaurant', 62.40, 'Debit', 'Dining', '2026-12-06T19:00:00-06:00'),
        ('Auto Insurance', 180.00, 'Debit', 'Insurance', '2026-12-07T09:00:00-06:00'),
        ('Merchant Refund', 95.00, 'Credit', 'Refund', '2026-12-08T13:00:00-06:00');

    PRINT 'Sample transactions inserted successfully.';
END
ELSE
BEGIN
    PRINT 'Transaction data already exists. Skipping seed.';
END;
GO