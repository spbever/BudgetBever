using BudgetBever.Core.Models;
using BudgetBever.Core.Services;
using BudgetBever.UI.ViewModels;
using BudgetBever.UI.Windows;
using System.Windows;
using System.Windows.Controls;

namespace BudgetBever.UI;

public partial class MainWindow : Window
{
    private readonly AccountService _accountService;
    private readonly TransactionService _transactionService;
    private Account? _currentAccount;

    public MainWindow()
    {
        InitializeComponent();
        _accountService = new AccountService(App.CreateContext);
        _transactionService = new TransactionService(App.CreateContext);
        Loaded += async (_, _) => await LoadAccountsAsync();
    }

    private async Task LoadAccountsAsync()
    {
        var previousId = _currentAccount?.Id;
        var accounts = await _accountService.GetAllAsync();
        AccountSelector.ItemsSource = accounts;
        var toSelect = accounts.FirstOrDefault(a => a.Id == previousId) ?? accounts.FirstOrDefault();
        AccountSelector.SelectedItem = toSelect;
        if (toSelect is null)
            await PromptCreateFirstAccountAsync();
    }

    private async Task PromptCreateFirstAccountAsync()
    {
        var dlg = new AccountDialog();
        if (dlg.ShowDialog() == true)
        {
            await _accountService.CreateAsync(dlg.AccountName, dlg.StartingBalance);
            await LoadAccountsAsync();
        }
    }

    private async Task LoadLedgerAsync()
    {
        if (_currentAccount is null) return;

        var transactions = await _transactionService.GetForAccountAsync(_currentAccount.Id);
        var rows = new List<LedgerRowViewModel>();
        decimal balance = _currentAccount.StartingBalance;

        foreach (var t in transactions)
        {
            balance += t.Amount;
            rows.Add(new LedgerRowViewModel(t) { RunningBalance = balance });
        }

        LedgerGrid.ItemsSource = rows;
        CurrentBalanceText.Text = balance.ToString("C");
        StatusText.Text = $"{transactions.Count} transaction(s)";
    }

    private LedgerRowViewModel? SelectedRow =>
        LedgerGrid.SelectedItem as LedgerRowViewModel;

    // ── Event handlers ──────────────────────────────────────────────────────

    private async void AccountSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _currentAccount = AccountSelector.SelectedItem as Account;
        await LoadLedgerAsync();
    }

    private async void NewAccount_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new AccountDialog();
        if (dlg.ShowDialog() == true)
        {
            await _accountService.CreateAsync(dlg.AccountName, dlg.StartingBalance);
            await LoadAccountsAsync();
        }
    }

    private async void EditAccount_Click(object sender, RoutedEventArgs e)
    {
        if (_currentAccount is null) return;
        var dlg = new AccountDialog(_currentAccount);
        if (dlg.ShowDialog() == true)
        {
            _currentAccount.Name = dlg.AccountName;
            _currentAccount.StartingBalance = dlg.StartingBalance;
            await _accountService.UpdateAsync(_currentAccount);
            await LoadAccountsAsync();
        }
    }

    private async void AddTransaction_Click(object sender, RoutedEventArgs e)
    {
        if (_currentAccount is null) return;
        var dlg = new TransactionDialog(_currentAccount.Id);
        if (dlg.ShowDialog() == true)
        {
            await _transactionService.AddAsync(dlg.Result!, dlg.TagNames);
            await LoadLedgerAsync();
        }
    }

    private async void EditTransaction_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedRow is null) return;
        var dlg = new TransactionDialog(_currentAccount!.Id, SelectedRow.Transaction);
        if (dlg.ShowDialog() == true)
        {
            await _transactionService.UpdateAsync(dlg.Result!, dlg.TagNames);
            await LoadLedgerAsync();
        }
    }

    private async void DeleteTransaction_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedRow is null) return;
        var confirm = MessageBox.Show(
            $"Delete transaction '{SelectedRow.Description}'?",
            "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (confirm == MessageBoxResult.Yes)
        {
            await _transactionService.DeleteAsync(SelectedRow.Id);
            await LoadLedgerAsync();
        }
    }

    private async void ToggleCleared_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedRow is null) return;
        await _transactionService.ToggleClearedAsync(SelectedRow.Id);
        await LoadLedgerAsync();
    }

    private async void LedgerGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (SelectedRow is null || _currentAccount is null) return;
        var dlg = new TransactionDialog(_currentAccount.Id, SelectedRow.Transaction);
        if (dlg.ShowDialog() == true)
        {
            await _transactionService.UpdateAsync(dlg.Result!, dlg.TagNames);
            await LoadLedgerAsync();
        }
    }
}
