namespace ExpenseTracker.Models
{
    public record Expense
    (
        int Id,
        decimal Amount,
        string Category,
        string Description,
        DateTimeOffset Date
    );
}
