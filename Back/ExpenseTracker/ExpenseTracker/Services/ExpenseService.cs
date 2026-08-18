using ExpenseTracker.Models;
using System.Collections.Concurrent;

namespace ExpenseTracker.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly ILogger<ExpenseService> _logger;
        private int _id;
        private readonly ConcurrentDictionary<int, Expense> _expenses = new();

        public ExpenseService(ILogger<ExpenseService> logger)
        {
            _logger = logger;
        }

        public Expense Create(ExpenseRequest request)
        {
            var id = Interlocked.Increment(ref _id);
            var expense = new Expense(
                id,
                request.Amount,
                request.Category.Trim(),
                request.Description.Trim(),
                request.Date!.Value
            );

            _expenses[id] = expense;

            _logger.LogInformation(
                "Expense {ExpenseId} created in category {Category}",
                expense.Id,
                expense.Category);

            return expense;
        }

        public bool Delete(int id)
        {
            if (_expenses.TryRemove(id, out _))
            {
                _logger.LogInformation("Expense {ExpenseId} deleted", id);
                return true;
            }

            _logger.LogWarning("Delete requested for unknown expense {ExpenseId}", id);
            return false;
        }

        public IReadOnlyCollection<Expense> GetExpenses(string? category = null, DateTimeOffset? initialDate = null, DateTimeOffset? finalDate = null)
        {
            IEnumerable<Expense> query = _expenses.Values.ToArray();

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(expense =>
                    string.Equals(
                        expense.Category,
                        category.Trim(),
                        StringComparison.OrdinalIgnoreCase));
            }

            if (initialDate.HasValue)
            {
                query = query.Where(expense =>
                    expense.Date.Date >= initialDate.Value.Date);
            }

            if (finalDate.HasValue)
            {
                query = query.Where(expense =>
                    expense.Date.Date <= finalDate.Value.Date);
            }

            return query
                .OrderByDescending(expense => expense.Date)
                .ToArray();
        }

        public ExpenseSummary GetSummary()
        {

            var totalsByCategory = _expenses.Values
                .ToArray()
                .GroupBy(
                    expense => expense.Category,
                    StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    group => group.Key,
                    group => group.Sum(expense => expense.Amount),
                    StringComparer.OrdinalIgnoreCase);

            var summary = new ExpenseSummary(
                Total: totalsByCategory.Values.Sum(),
                SummaryPerCategory: totalsByCategory);

            return summary;
        }
    }
}
