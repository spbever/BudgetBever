using BudgetBever.Core.Models;

namespace BudgetBever.UI.ViewModels;

public class LedgerRowViewModel
{
    public Transaction Transaction { get; }
    public decimal RunningBalance { get; set; }

    public LedgerRowViewModel(Transaction t) => Transaction = t;

    public int Id => Transaction.Id;
    public DateTime Date => Transaction.Date;
    public string Description => Transaction.Description;
    public bool IsCleared => Transaction.IsCleared;
    public bool IsRecurring => Transaction.IsRecurring;

    public string TagDisplay => string.Join(", ", Transaction.Tags.Select(t => t.Name));

    public string DebitDisplay => Transaction.Amount < 0
        ? Math.Abs(Transaction.Amount).ToString("C")
        : string.Empty;

    public string CreditDisplay => Transaction.Amount > 0
        ? Transaction.Amount.ToString("C")
        : string.Empty;

    public string RecurringDisplay => Transaction.IsRecurring
        ? (Transaction.RecurrenceRule?.Frequency.ToString() ?? "Yes")
        : string.Empty;

    public bool IsNegativeBalance => RunningBalance < 0;
}
