
using BankingDashboard.API.Data;
using BankingDashboard.API.Interfaces;
using BankingDashboard.API.Repositories;
using BankingDashboard.API.Services;
using Microsoft.EntityFrameworkCore;
using BankingDashboard.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration
    .GetConnectionString("BankingConnection")
    ?? throw new InvalidOperationException(
        "Banking database connection string is missing.");

builder.Services.AddDbContext<BankingDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("ReactPolicy");
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
