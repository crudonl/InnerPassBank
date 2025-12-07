using InnerPassBank.API.Entities;
using Microsoft.EntityFrameworkCore;

// Зверни увагу: namespace тепер закінчується на .Infrastructure
namespace InnerPassBank.API.Infrastructure
{
    public class InnerPassDbContext : DbContext
    {
        public InnerPassDbContext(DbContextOptions<InnerPassDbContext> options) : base(options)
        {
        }

        // Таблиці (DbSet)
        public DbSet<Client> Clients { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Deposit> Deposits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Налаштування точності для грошей (decimal)
            modelBuilder.Entity<Account>()
                .Property(a => a.Balance)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Deposit>()
                .Property(d => d.AccruedInterest)
                .HasColumnType("decimal(18,2)");
        }
    }
}