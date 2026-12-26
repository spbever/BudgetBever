using Microsoft.EntityFrameworkCore;

namespace BudgetBever.Data;

public static class BudgetContextFactory
{
    private static string DbPath =>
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
        ctx.Database.EnsureCreated();
        return ctx;
    }
}
