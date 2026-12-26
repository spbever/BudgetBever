using BudgetBever.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgetBever.Core.Services;

public class AccountService(Func<DbContext> createContext)
{
    public async Task<List<Account>> GetAllAsync()
    {
        await using var db = createContext();
        return await db.Set<Account>().Where(a => a.IsActive).OrderBy(a => a.Name).ToListAsync();
    }

    public async Task<Account> CreateAsync(string name, decimal startingBalance)
    {
        await using var db = createContext();
        var account = new Account { Name = name, StartingBalance = startingBalance };
        db.Set<Account>().Add(account);
        await db.SaveChangesAsync();
        return account;
    }

    public async Task UpdateAsync(Account account)
    {
        await using var db = createContext();
        db.Set<Account>().Update(account);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int accountId)
    {
        await using var db = createContext();
        var account = await db.Set<Account>().FindAsync(accountId);
        if (account is null) return;
        account.IsActive = false;
        await db.SaveChangesAsync();
    }
}
