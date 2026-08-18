namespace ExpenseTracker.Models
{
    public record ExpenseSummary
    (
        decimal Total,
        IReadOnlyDictionary<string, decimal> SummaryPerCategory
    );
}
