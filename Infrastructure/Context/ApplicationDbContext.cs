using App.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Context
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; } = null!;
        public DbSet<AccountBalance> AccountBalances { get; set; } = null!;
        public DbSet<InterestType> InterestTypes { get; set; } = null!;

        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>()
                .HasMany(a => a.accountBalances)
                .WithOne()
                .HasForeignKey(ab => ab.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AccountBalance>()
                .HasOne(ab => ab.InterestType)
                .WithMany()
                .HasForeignKey(ab => ab.InterestTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}