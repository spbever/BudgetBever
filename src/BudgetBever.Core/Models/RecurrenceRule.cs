namespace BudgetBever.Core.Models;

public class RecurrenceRule
{
    public int Id { get; set; }
    public RecurrenceFrequency Frequency { get; set; }

    /// <summary>Interval for EveryNDays / EveryNWeeks</summary>
    public int? Interval { get; set; }

    /// <summary>Day of month (1-31) for SetDayOfMonth</summary>
    public int? DayOfMonth { get; set; }

    /// <summary>When true, amount = average of past N occurrences rather than a fixed value</summary>
    public bool UseAverageAmount { get; set; }
    public int? AverageLookbackCount { get; set; }

    public int TransactionId { get; set; }
    public Transaction Transaction { get; set; } = null!;
}
