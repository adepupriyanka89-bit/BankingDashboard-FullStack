USE BankingDashboardDB;
GO

-- Staging table for SSIS transaction imports
IF OBJECT_ID('dbo.TransactionsStaging', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TransactionsStaging
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Description NVARCHAR(250) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        Type NVARCHAR(10) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        TransactionDate DATE NOT NULL
    );
END;
GO