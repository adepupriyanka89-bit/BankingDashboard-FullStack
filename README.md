
# Banking Dashboard — Full Stack Application

![Banking Dashboard CI](https://github.com/adepupriyanka89-bit/BankingDashboard-FullStack/actions/workflows/ci.yml/badge.svg)

A full-stack banking transaction dashboard built using ASP.NET Core Web API, .NET 8, React, TypeScript, and SQL Server. The application displays account balances, income, expenses, and transaction history through a responsive user interface.

## Application Screenshot

![Banking Dashboard UI](banking-dashboard.png)

## Technologies Used

- Backend: C#, .NET 8, ASP.NET Core Web API
- Frontend: React, TypeScript, HTML, CSS
- Database: SQL Server, T-SQL
- Data Access: Entity Framework Core, LINQ, Stored Procedures
- API Documentation and Testing: Swagger
- Development Tools: Visual Studio, SSMS, Vite, Git, GitHub
- API Communication: REST API, Fetch API, JSON

## Features

- Account balance, total income, and expense summary
- Transaction history with search functionality
- Retrieve individual transactions by ID
- SQL Server database integration
- Account summary calculations using a stored procedure
- Repository and Service design patterns
- Dependency injection
- Asynchronous database operations
- Global exception handling and error logging
- Application health check endpoint
- Color-coded credit and debit transactions
- Responsive layout for desktop and mobile screens

## Application Architecture

The backend follows a layered architecture to separate API requests, business logic, and database operations.

React UI → Controller → Service → Repository → SQL Server

## Project Structure

- `BankingDashboard.API/` - ASP.NET Core backend
- `Controllers/` - REST API endpoints
- `Services/` - Business logic
- `Repositories/` - Database operations
- `Interfaces/` - Service and repository contracts
- `Models/` - Database entities
- `DTOs/` - API response models
- `Data/` - Entity Framework database context
- `Middleware/` - Global exception handling
- `Migrations/` - Database schema migrations
- `Database/` - SQL scripts and stored procedures
- `banking-dashboard-ui/` - React and TypeScript frontend
- `BankingDashboard.sln` - Visual Studio solution

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/Transactions | Retrieve all transactions |
| GET | /api/Transactions/{id} | Retrieve a transaction by ID |
| GET | /api/Transactions/summary | Retrieve account summary |
| GET | /health | Check application health |

Swagger UI:

https://localhost:7069/swagger/index.html

## Database Setup

1. Install SQL Server and SQL Server Management Studio.
2. Configure the BankingConnection connection string for your local SQL Server instance.
3. Open the solution in Visual Studio.
4. Open Package Manager Console and select BankingDashboard.API as the default project.
5. Run `Update-Database` to create the database and tables.
6. Execute the following scripts from the Database folder in SSMS:

   - `01_SeedTransactions.sql`
   - `02_GetAccountSummary.sql`

The seed script inserts sample transactions when the Transactions table is empty.

The stored procedure `dbo.usp_GetAccountSummary` calculates total income, total expenses, account balance, and transaction count.

## Run Locally

### Backend

1. Install the .NET 8 SDK.
2. Complete the database setup.
3. Open `BankingDashboard.sln` in Visual Studio.
4. Run the BankingDashboard.API project using HTTPS.
5. Open Swagger to test the API endpoints.

### Frontend

1. Install Node.js and npm.
2. Open a terminal inside `banking-dashboard-ui`.
3. Run `npm install`.
4. Run `npm run dev`.
5. Open `http://localhost:5173` in your browser.

Keep the backend running while using the frontend. The frontend connects to the local API at `https://localhost:7069`.

The local HTTPS development certificate may need to be trusted.

## API Testing

The transaction APIs were manually tested using Swagger.

- Retrieve all transactions - 200 OK
- Retrieve an existing transaction - 200 OK
- Retrieve a nonexistent transaction - 404 Not Found
- Retrieve account summary - 200 OK

Account summary results were also validated against the SQL Server stored procedure output.


## Accessibility Testing

The Banking Dashboard was evaluated against WCAG 2.1 AA accessibility criteria using axe DevTools and manual keyboard testing.

### Automated Accessibility Testing

- Testing tool: axe DevTools
- Accessibility standard: WCAG 2.1 AA
- Total automated violations: 0
- Critical issues: 0
- Serious issues: 0
- Moderate issues: 0
- Minor issues: 0

![Accessibility Testing Results](axe-accessibility-results.png)

### Manual Keyboard Testing

- Forward navigation using Tab - Passed
- Backward navigation using Shift + Tab - Passed
- Visible keyboard focus indicators - Passed
- Transaction search functionality - Passed
- Empty search result validation - Passed
- Search reset and transaction restoration - Passed

### Accessibility Improvements

- Semantic HTML elements
- Accessible search field labels
- Descriptive table column headers
- Improved color contrast
- Visible keyboard focus indicators
- Accessible loading and error messages
- Responsive dashboard layout

The automated scan detected zero accessibility violations.
These results do not establish full WCAG 2.1 AA compliance.

## Automated Testing and Code Coverage

The application includes 24 automated tests using xUnit,
Moq, SQL Server, and ASP.NET Core WebApplicationFactory.

### Test Results

| Testing Component | Passed |
|-------------------|--------|
| Transaction Service | 6 |
| Transactions Controller | 4 |
| Exception Middleware | 3 |
| Repository Integration | 6 |
| API Integration | 5 |
| Total | 24 |

### Code Coverage

- Overall line coverage: 62.9%
- Overall branch coverage: 75%
- Non-migration backend line coverage: 100%
- Total tests passed: 24
- Failed tests: 0

Integration tests use a dedicated SQL Server test database
(BankingDashboardTestDB) to isolate application data.
Repository tests use transaction rollback to prevent
persistent changes to test data.

The overall coverage includes EF Core migration files.
Full branch coverage has not yet been achieved.

### Coverage Report

![Code Coverage Report](code-coverage.png)

### Running Automated Tests

Prerequisites:
- .NET 8 SDK
- SQL Server
- BankingDashboardTestDB with EF Core migrations applied
- dbo.usp_GetAccountSummary stored procedure
- Empty test Transactions table

```powershell
dotnet test BankingDashboard.Tests/BankingDashboard.Tests.csproj
```

### Generating Code Coverage

```powershell
dotnet test BankingDashboard.Tests/BankingDashboard.Tests.csproj --collect:"XPlat Code Coverage"
```


## Future Improvements

- Dashboard charts and visual reports
- Transaction category and date filters
- Automated unit and integration tests
- Authentication and authorization
- Cloud deployment

## Project Purpose

This is a learning and portfolio project demonstrating full-stack application development, REST API integration, layered architecture, and SQL Server database operations.

All transaction data is fictional. The application is not connected to a real bank or customer accounts.

## SSIS - ETL Pipeline

Implemented a SQL Server Integration Services (SSIS)
package to import banking transactions from CSV files
into SQL Server.

### SSIS Execution Screenshot

![SSIS ETL Execution](ssis-execution.png)

### ETL Workflow

- Extract transaction data using Flat File Source.
- Transform data using Data Conversion.
- Load records into the TransactionsStaging table
  using OLE DB Destination.
- Validate imported records using SQL queries.

### Execution Results

- Records extracted: 4
- Records transformed: 4
- Records loaded: 4
- Execution status: Successful

The package currently loads data into a staging table.
Repeated execution may insert duplicate records.
