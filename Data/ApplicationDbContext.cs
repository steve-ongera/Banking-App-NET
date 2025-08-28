using Microsoft.EntityFrameworkCore;

namespace BankingApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Unique phone number
            builder.Entity<Account>()
                .HasIndex(a => a.PhoneNumber)
                .IsUnique();

            // decimal precision
            builder.Entity<Account>()
                .Property(a => a.Balance)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");

            // Seed example customers & accounts
            builder.Entity<Customer>().HasData(
                new Customer { Id = 1, IdentificationNumber = "38881818", FullName = "Steve" },
                new Customer { Id = 2, IdentificationNumber = "38881819", FullName = "Agnes" }
            );

            builder.Entity<Account>().HasData(
                new Account { Id = 1, PhoneNumber = "0757790687", Balance = 1000m, CustomerId = 1 },
                new Account { Id = 2, PhoneNumber = "0725679200", Balance = 500m, CustomerId = 2 }
            );
        }
    }
}
