using BudgetBever.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgetBever.Core.Services;

public class AccountService(DbContext db)
{
    private DbSet<Account> Accounts => db.Set<Account>();

    public async Task<List<Account>> GetAllAsync() =>
        await Accounts.Where(a => a.IsActive).OrderBy(a => a.Name).ToListAsync();

    public async Task<Account> CreateAsync(string name, decimal startingBalance)
    {
        var account = new Account { Name = name, StartingBalance = startingBalance };
        Accounts.Add(account);
        await db.SaveChangesAsync();
        return account;
    }

    public async Task UpdateAsync(Account account)
    {
        Accounts.Update(account);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int accountId)
    {
        var account = await Accounts.FindAsync(accountId);
        if (account is null) return;
        account.IsActive = false;
        await db.SaveChangesAsync();
    }
}
