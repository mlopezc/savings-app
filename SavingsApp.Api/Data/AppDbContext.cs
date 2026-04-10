using Microsoft.EntityFrameworkCore;
using SavingsApp.Api.Models;

namespace SavingsApp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(user => user.Email)
            .HasMaxLength(200);

        modelBuilder.Entity<Account>()
            .Property(account => account.Type)
            .HasMaxLength(20);

        modelBuilder.Entity<Account>()
            .Property(account => account.Currency)
            .HasMaxLength(3);

        modelBuilder.Entity<Transaction>()
            .Property(transaction => transaction.Amount)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<User>()
            .HasMany(user => user.Accounts)
            .WithOne(account => account.User)
            .HasForeignKey(account => account.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Account>()
            .HasMany(account => account.Transactions)
            .WithOne(transaction => transaction.Account)
            .HasForeignKey(transaction => transaction.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
