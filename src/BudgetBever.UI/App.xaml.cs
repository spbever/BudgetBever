using BudgetBever.Data;
using System.Windows;

namespace BudgetBever.UI;

public partial class App : Application
{
    public static BudgetContext Db { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        Db = BudgetContextFactory.Create();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Db?.Dispose();
        base.OnExit(e);
    }
}
