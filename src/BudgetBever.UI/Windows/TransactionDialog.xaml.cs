using BudgetBever.Core.Models;
using System.Windows;
using System.Windows.Controls;

namespace BudgetBever.UI.Windows;

public partial class TransactionDialog : Window
{
    private readonly int _accountId;
    private int _existingId;
    private int? _existingParentId;

    public Transaction? Result { get; private set; }
    public IEnumerable<string> TagNames { get; private set; } = [];

    public TransactionDialog(int accountId, Transaction? existing = null)
    {
        _accountId = accountId;
        InitializeComponent();

        FrequencyBox.ItemsSource = Enum.GetValues<RecurrenceFrequency>().ToList();
        FrequencyBox.SelectedIndex = 0;

        if (existing is not null)
            Populate(existing);
        else
            DatePicker.SelectedDate = DateTime.Today;

        DescriptionBox.Focus();
    }

    private void Populate(Transaction t)
    {
        _existingId = t.Id;
        _existingParentId = t.ParentTransactionId;
        DatePicker.SelectedDate = t.Date;
        DescriptionBox.Text = t.Description;
        AmountBox.Text = Math.Abs(t.Amount).ToString("F2");
        DebitRadio.IsChecked = t.Amount <= 0;
        CreditRadio.IsChecked = t.Amount > 0;
        ClearedCheck.IsChecked = t.IsCleared;
        TagsBox.Text = string.Join(", ", t.Tags.Select(tag => tag.Name));

        if (t.IsRecurring && t.RecurrenceRule is not null)
        {
            RecurringCheck.IsChecked = true;
            FrequencyBox.SelectedItem = t.RecurrenceRule.Frequency;
            if (t.RecurrenceRule.Interval.HasValue)
                IntervalBox.Text = t.RecurrenceRule.Interval.Value.ToString();
            if (t.RecurrenceRule.DayOfMonth.HasValue)
                DayOfMonthBox.Text = t.RecurrenceRule.DayOfMonth.Value.ToString();
            UseAverageCheck.IsChecked = t.RecurrenceRule.UseAverageAmount;
            if (t.RecurrenceRule.AverageLookbackCount.HasValue)
                LookbackBox.Text = t.RecurrenceRule.AverageLookbackCount.Value.ToString();
        }
    }

    private void RecurringCheck_Checked(object sender, RoutedEventArgs e) =>
        RecurrencePanel.Visibility = Visibility.Visible;

    private void RecurringCheck_Unchecked(object sender, RoutedEventArgs e)
    {
        RecurrencePanel.Visibility = Visibility.Collapsed;
        AverageLookbackPanel.Visibility = Visibility.Collapsed;
    }

    private void FrequencyBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (FrequencyBox.SelectedItem is not RecurrenceFrequency freq) return;

        bool needsInterval = freq is RecurrenceFrequency.EveryNDays or RecurrenceFrequency.EveryNWeeks;
        bool needsDay = freq == RecurrenceFrequency.SetDayOfMonth;

        IntervalLabel.Visibility = needsInterval ? Visibility.Visible : Visibility.Collapsed;
        IntervalBox.Visibility = needsInterval ? Visibility.Visible : Visibility.Collapsed;
        DayOfMonthLabel.Visibility = needsDay ? Visibility.Visible : Visibility.Collapsed;
        DayOfMonthBox.Visibility = needsDay ? Visibility.Visible : Visibility.Collapsed;
    }

    private void UseAverageCheck_Checked(object sender, RoutedEventArgs e) =>
        AverageLookbackPanel.Visibility = Visibility.Visible;

    private void UseAverageCheck_Unchecked(object sender, RoutedEventArgs e) =>
        AverageLookbackPanel.Visibility = Visibility.Collapsed;

    private void OK_Click(object sender, RoutedEventArgs e)
    {
        if (DatePicker.SelectedDate is null)
        {
            MessageBox.Show("Please select a date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!decimal.TryParse(AmountBox.Text, out var amount) || amount < 0)
        {
            MessageBox.Show("Enter a valid positive amount.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (DebitRadio.IsChecked == true) amount = -amount;

        RecurrenceRule? rule = null;
        if (RecurringCheck.IsChecked == true && FrequencyBox.SelectedItem is RecurrenceFrequency freq)
        {
            rule = new RecurrenceRule { Frequency = freq };

            if (freq is RecurrenceFrequency.EveryNDays or RecurrenceFrequency.EveryNWeeks)
            {
                if (!int.TryParse(IntervalBox.Text, out var interval) || interval < 1)
                {
                    MessageBox.Show("Enter a valid interval (1 or more).", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                rule.Interval = interval;
            }

            if (freq == RecurrenceFrequency.SetDayOfMonth)
            {
                if (!int.TryParse(DayOfMonthBox.Text, out var dom) || dom < 1 || dom > 31)
                {
                    MessageBox.Show("Day of month must be 1–31.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                rule.DayOfMonth = dom;
            }

            rule.UseAverageAmount = UseAverageCheck.IsChecked == true;
            if (rule.UseAverageAmount && int.TryParse(LookbackBox.Text, out var lookback) && lookback > 0)
                rule.AverageLookbackCount = lookback;
        }

        Result = new Transaction
        {
            Id = _existingId,
            ParentTransactionId = _existingParentId,
            AccountId = _accountId,
            Date = DatePicker.SelectedDate.Value,
            Description = DescriptionBox.Text.Trim(),
            Amount = amount,
            IsCleared = ClearedCheck.IsChecked == true,
            IsRecurring = RecurringCheck.IsChecked == true,
            RecurrenceRule = rule
        };

        TagNames = TagsBox.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        DialogResult = true;
    }
}
