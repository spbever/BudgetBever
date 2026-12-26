using BudgetBever.Data;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace BudgetBever.UI;

public partial class App : Application
{
    public static Func<DbContext> CreateContext { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        using var ctx = BudgetContextFactory.Create();
        ctx.Database.Migrate();
        CreateContext = BudgetContextFactory.Create;
    }
}
