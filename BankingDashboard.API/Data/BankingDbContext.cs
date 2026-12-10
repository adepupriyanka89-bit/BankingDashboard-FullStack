
using BankingDashboard.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingDashboard.API.Data
{
    public class BankingDbContext : DbContext
    {
        public BankingDbContext(
            DbContextOptions<BankingDbContext> options)
            : base(options)
        {
        }

        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.ToTable("Transactions");

                entity.HasKey(t => t.Id);

                entity.Property(t => t.Description)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(t => t.Amount)
                    .HasPrecision(18, 2);

                entity.Property(t => t.Category)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(t => t.Type)
                    .HasConversion<string>()
                    .HasMaxLength(10);

                entity.HasIndex(t => t.TransactionDate);
            });
        }
    }
}
