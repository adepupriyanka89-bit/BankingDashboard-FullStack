using BankingDashboard.API.Data;
using BankingDashboard.API.Interfaces;
using BankingDashboard.API.Repositories;
using BankingDashboard.API.Services;
using Microsoft.EntityFrameworkCore;
using BankingDashboard.API.Middleware;

// Initialize the application builder and load configuration.
var builder = WebApplication.CreateBuilder(args);

// Register API controllers and configure Swagger
// for API documentation and testing.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Retrieve the database connection string from application
// configuration and fail early if it is missing.
var connectionString = builder.Configuration
    .GetConnectionString("BankingConnection")
    ?? throw new InvalidOperationException(
        "Banking database connection string is missing.");

// Configure Entity Framework Core to use SQL Server.
builder.Services.AddDbContext<BankingDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register repository and service dependencies with a
// scoped lifetime to maintain one instance per HTTP request.
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

// Register standardized error response services
// and application health check services.
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

// Configure CORS to allow requests from the local React
// application running on the Vite development server.
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Build the application with the registered services.
var app = builder.Build();

// Register global exception middleware to handle
// unhandled exceptions across the request pipeline.
app.UseMiddleware<ExceptionMiddleware>();

// Enable Swagger only in the development environment.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirect incoming HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Apply the CORS policy before authorization.
app.UseCors("ReactPolicy");

// Enable authorization middleware for protected endpoints.
app.UseAuthorization();

// Map controller routes to their corresponding API endpoints.
app.MapControllers();

// Expose a health endpoint for application availability checks.
app.MapHealthChecks("/health");

// Start the application and listen for incoming requests.
app.Run();
// Expose the application entry point for integration testing.
public partial class Program { }