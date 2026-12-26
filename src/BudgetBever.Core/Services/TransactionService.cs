using BudgetBever.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgetBever.Core.Services;

public class TransactionService(DbContext db)
{
    private DbSet<Transaction> Transactions => db.Set<Transaction>();
    private DbSet<Tag> Tags => db.Set<Tag>();

    public async Task<List<Transaction>> GetForAccountAsync(int accountId) =>
        await Transactions
            .Where(t => t.AccountId == accountId)
            .Include(t => t.Tags)
            .Include(t => t.RecurrenceRule)
            .OrderBy(t => t.Date)
            .ThenBy(t => t.Id)
            .ToListAsync();

    public async Task<Transaction> AddAsync(Transaction transaction, IEnumerable<string> tagNames)
    {
        await AttachTagsAsync(transaction, tagNames);
        Transactions.Add(transaction);
        await db.SaveChangesAsync();
        return transaction;
    }

    public async Task UpdateAsync(Transaction transaction, IEnumerable<string> tagNames)
    {
        var existing = await Transactions
            .Include(t => t.Tags)
            .Include(t => t.RecurrenceRule)
            .FirstAsync(t => t.Id == transaction.Id);

        db.Entry(existing).CurrentValues.SetValues(transaction);
        existing.Tags.Clear();
        await AttachTagsAsync(existing, tagNames);

        if (transaction.RecurrenceRule is not null)
        {
            if (existing.RecurrenceRule is null)
                existing.RecurrenceRule = transaction.RecurrenceRule;
            else
                db.Entry(existing.RecurrenceRule).CurrentValues.SetValues(transaction.RecurrenceRule);
        }
        else if (existing.RecurrenceRule is not null)
        {
            db.Remove(existing.RecurrenceRule);
            existing.RecurrenceRule = null;
        }

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int transactionId)
    {
        var t = await Transactions.FindAsync(transactionId);
        if (t is null) return;
        Transactions.Remove(t);
        await db.SaveChangesAsync();
    }

    public async Task ToggleClearedAsync(int transactionId)
    {
        var t = await Transactions.FindAsync(transactionId);
        if (t is null) return;
        t.IsCleared = !t.IsCleared;
        await db.SaveChangesAsync();
    }

    public decimal GetRunningBalance(decimal startingBalance, IEnumerable<Transaction> orderedTransactions, int upToId)
    {
        var balance = startingBalance;
        foreach (var t in orderedTransactions)
        {
            balance += t.Amount;
            if (t.Id == upToId) break;
        }
        return balance;
    }

    public async Task<decimal> GetAverageAmountAsync(int parentTransactionId, int lookback)
    {
        var amounts = await Transactions
            .Where(t => t.ParentTransactionId == parentTransactionId)
            .OrderByDescending(t => t.Date)
            .Take(lookback)
            .Select(t => t.Amount)
            .ToListAsync();

        return amounts.Count == 0 ? 0 : amounts.Average();
    }

    private async Task AttachTagsAsync(Transaction transaction, IEnumerable<string> tagNames)
    {
        foreach (var name in tagNames.Select(n => n.Trim()).Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var tag = await Tags.FirstOrDefaultAsync(t => t.Name == name)
                      ?? Tags.Add(new Tag { Name = name }).Entity;
            transaction.Tags.Add(tag);
        }
    }
}
