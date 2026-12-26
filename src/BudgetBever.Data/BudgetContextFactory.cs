using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BudgetBever.Data;

public static class BudgetContextFactory
{
    public static string DbPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "BudgetBever",
            "budget.db");

    public static BudgetContext Create()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);

        var options = new DbContextOptionsBuilder<BudgetContext>()
            .UseSqlite($"Data Source={DbPath}")
            .Options;

        var ctx = new BudgetContext(options);
        ctx.Database.Migrate();
        return ctx;
    }
}

public class BudgetContextDesignTimeFactory : IDesignTimeDbContextFactory<BudgetContext>
{
    public BudgetContext CreateDbContext(string[] args) => BudgetContextFactory.Create();
}
