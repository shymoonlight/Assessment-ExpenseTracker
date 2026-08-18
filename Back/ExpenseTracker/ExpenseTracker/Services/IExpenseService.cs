using ExpenseTracker.Models;

namespace ExpenseTracker.Services
{
    public interface IExpenseService
    {
        Expense Create(ExpenseRequest request);
        
        IReadOnlyCollection<Expense> GetExpenses(
            string? category = null,
            DateTimeOffset? initialDate = null,
            DateTimeOffset? finalDate = null
        );

        bool Delete(int id);

        ExpenseSummary GetSummary();
    }
}
