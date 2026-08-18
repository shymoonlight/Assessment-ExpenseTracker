using ExpenseTracker.Models;
using ExpenseTracker.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace ExpenseTracker.Tests;

public class ExpenseServiceTests
{
    private readonly ExpenseService _service = new(NullLogger<ExpenseService>.Instance);

    [Fact]
    public void CreateNormalizesTextAndAssignsSequentialIds()
    {
        var first = _service.Create(Request(10, " Food ", " Lunch ", 10));
        var second = _service.Create(Request(20, "Travel", "Bus", 11));

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
        Assert.Equal("Food", first.Category);
        Assert.Equal("Lunch", first.Description);
    }

    [Fact]
    public void GetExpensesComposesCaseInsensitiveCategoryAndInclusiveDateFilters()
    {
        _service.Create(Request(10, "Food", "Start boundary", 10));
        _service.Create(Request(20, "FOOD", "End boundary", 12));
        _service.Create(Request(30, "Food", "Outside", 13));
        _service.Create(Request(40, "Travel", "Different category", 11));

        var results = _service.GetExpenses(
            "food",
            Date(10),
            Date(12));

        Assert.Equal(2, results.Count);
        Assert.Equal(
            ["End boundary", "Start boundary"],
            results.Select(expense => expense.Description));
    }

    [Fact]
    public void SummaryCombinesCategoryCasingAndCalculatesGrandTotal()
    {
        _service.Create(Request(10, "Food", "Lunch", 10));
        _service.Create(Request(15, "food", "Dinner", 11));
        _service.Create(Request(20, "Travel", "Bus", 12));

        var summary = _service.GetSummary();

        Assert.Equal(45, summary.Total);
        Assert.Equal(2, summary.SummaryPerCategory.Count);
        Assert.Equal(25, summary.SummaryPerCategory["FOOD"]);
        Assert.Equal(20, summary.SummaryPerCategory["travel"]);
    }

    [Fact]
    public void DeleteReturnsFalseForUnknownIdAndRemovesKnownExpense()
    {
        var expense = _service.Create(Request(10, "Food", "Lunch", 10));

        Assert.False(_service.Delete(999));
        Assert.True(_service.Delete(expense.Id));
        Assert.Empty(_service.GetExpenses());
    }

    private static ExpenseRequest Request(
        decimal amount,
        string category,
        string description,
        int day) => new()
        {
            Amount = amount,
            Category = category,
            Description = description,
            Date = Date(day)
        };

    private static DateTimeOffset Date(int day) =>
        new(2026, 8, day, 12, 0, 0, TimeSpan.FromHours(-6));
}
