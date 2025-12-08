using InnerPassBank.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnerPassBank.API.Infrastructure
{
    public class InnerPassDbContext : DbContext
    {
        public InnerPassDbContext(DbContextOptions<InnerPassDbContext> options) : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Deposit> Deposits { get; set; }
        public DbSet<Transaction> Transactions { get; set; } // <--- ДОДАЛИ ТУТ

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>()
                .Property(a => a.Balance)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Deposit>()
                .Property(d => d.AccruedInterest)
                .HasColumnType("decimal(18,2)");

            // <--- ДОДАЛИ ТУТ
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");
        }
    }
}