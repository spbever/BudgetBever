using BudgetBever.Core.Models;
using System.Windows;

namespace BudgetBever.UI.Windows;

public partial class AccountDialog : Window
{
    public string AccountName { get; private set; } = string.Empty;
    public decimal StartingBalance { get; private set; }

    public AccountDialog(Account? existing = null)
    {
        InitializeComponent();
        if (existing is not null)
        {
            NameBox.Text = existing.Name;
            BalanceBox.Text = existing.StartingBalance.ToString("F2");
        }
        NameBox.Focus();
    }

    private void OK_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            MessageBox.Show("Account name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!decimal.TryParse(BalanceBox.Text, out var balance))
        {
            MessageBox.Show("Enter a valid starting balance.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        AccountName = NameBox.Text.Trim();
        StartingBalance = balance;
        DialogResult = true;
    }
}
