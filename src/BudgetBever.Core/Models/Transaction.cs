namespace BudgetBever.Core.Models;

public class Transaction
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;

    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;

    /// <summary>Positive = credit, negative = debit. UI handles sign display.</summary>
    public decimal Amount { get; set; }

    public bool IsCleared { get; set; }
    public bool IsRecurring { get; set; }

    public RecurrenceRule? RecurrenceRule { get; set; }

    /// <summary>For generated recurring instances, links back to the template transaction.</summary>
    public int? ParentTransactionId { get; set; }
    public Transaction? ParentTransaction { get; set; }

    public ICollection<Tag> Tags { get; set; } = [];
}
