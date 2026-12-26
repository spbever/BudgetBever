using BudgetBever.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgetBever.Data;

public class BudgetContext : DbContext
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<RecurrenceRule> RecurrenceRules => Set<RecurrenceRule>();

    public BudgetContext(DbContextOptions<BudgetContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.RecurrenceRule)
            .WithOne(r => r.Transaction)
            .HasForeignKey<RecurrenceRule>(r => r.TransactionId);

        modelBuilder.Entity<Transaction>()
            .HasMany(t => t.Tags)
            .WithMany(t => t.Transactions)
            .UsingEntity("TransactionTags");

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.ParentTransaction)
            .WithMany()
            .HasForeignKey(t => t.ParentTransactionId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Transaction>()
            .Property(t => t.Amount)
            .HasColumnType("TEXT");

        modelBuilder.Entity<Account>()
            .Property(a => a.StartingBalance)
            .HasColumnType("TEXT");

        modelBuilder.Entity<Tag>()
            .HasIndex(t => t.Name)
            .IsUnique();
    }
}
