using BudgetBever.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgetBever.Core.Services;

public class TransactionService(Func<DbContext> createContext)
{
    public async Task<List<Transaction>> GetForAccountAsync(int accountId)
    {
        await using var db = createContext();
        return await db.Set<Transaction>()
            .Where(t => t.AccountId == accountId)
            .Include(t => t.Tags)
            .Include(t => t.RecurrenceRule)
            .OrderBy(t => t.Date)
            .ThenBy(t => t.Id)
            .ToListAsync();
    }

    public async Task<Transaction> AddAsync(Transaction transaction, IEnumerable<string> tagNames)
    {
        await using var db = createContext();
        await AttachTagsAsync(transaction, tagNames, db);
        db.Set<Transaction>().Add(transaction);
        await db.SaveChangesAsync();
        return transaction;
    }

    public async Task UpdateAsync(Transaction transaction, IEnumerable<string> tagNames)
    {
        await using var db = createContext();
        var existing = await db.Set<Transaction>()
            .Include(t => t.Tags)
            .Include(t => t.RecurrenceRule)
            .FirstAsync(t => t.Id == transaction.Id);

        existing.Date = transaction.Date;
        existing.Description = transaction.Description;
        existing.Amount = transaction.Amount;
        existing.IsCleared = transaction.IsCleared;
        existing.IsRecurring = transaction.IsRecurring;
        existing.ParentTransactionId = transaction.ParentTransactionId;

        existing.Tags.Clear();
        await AttachTagsAsync(existing, tagNames, db);

        if (transaction.RecurrenceRule is not null)
        {
            if (existing.RecurrenceRule is null)
                existing.RecurrenceRule = new RecurrenceRule();

            existing.RecurrenceRule.Frequency = transaction.RecurrenceRule.Frequency;
            existing.RecurrenceRule.Interval = transaction.RecurrenceRule.Interval;
            existing.RecurrenceRule.DayOfMonth = transaction.RecurrenceRule.DayOfMonth;
            existing.RecurrenceRule.UseAverageAmount = transaction.RecurrenceRule.UseAverageAmount;
            existing.RecurrenceRule.AverageLookbackCount = transaction.RecurrenceRule.AverageLookbackCount;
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
        await using var db = createContext();
        var t = await db.Set<Transaction>().FindAsync(transactionId);
        if (t is null) return;
        db.Set<Transaction>().Remove(t);
        await db.SaveChangesAsync();
    }

    public async Task ToggleClearedAsync(int transactionId)
    {
        await using var db = createContext();
        var t = await db.Set<Transaction>().FindAsync(transactionId);
        if (t is null) return;
        t.IsCleared = !t.IsCleared;
        await db.SaveChangesAsync();
    }

    public async Task<decimal> GetAverageAmountAsync(int parentTransactionId, int lookback)
    {
        await using var db = createContext();
        var amounts = await db.Set<Transaction>()
            .Where(t => t.ParentTransactionId == parentTransactionId)
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Take(lookback)
            .Select(t => t.Amount)
            .ToListAsync();

        return amounts.Count == 0 ? 0 : amounts.Average();
    }

    private static async Task AttachTagsAsync(Transaction transaction, IEnumerable<string> tagNames, DbContext db)
    {
        foreach (var name in tagNames.Select(n => n.Trim()).Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var tag = await db.Set<Tag>().FirstOrDefaultAsync(t => t.Name == name)
                      ?? db.Set<Tag>().Add(new Tag { Name = name }).Entity;
            transaction.Tags.Add(tag);
        }
    }
}
