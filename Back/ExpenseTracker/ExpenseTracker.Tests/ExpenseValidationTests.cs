using ExpenseTracker.Models;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Tests;

public class ExpenseValidationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AmountMustBeGreaterThanZero(decimal amount)
    {
        var request = ValidRequest();
        request.Amount = amount;

        var errors = Validate(request);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(ExpenseRequest.Amount)));
    }

    [Fact]
    public void FutureDateIsRejected()
    {
        var request = ValidRequest();
        request.Date = DateTimeOffset.Now.AddDays(1);

        var errors = Validate(request);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(ExpenseRequest.Date)));
    }

    [Fact]
    public void MissingDateIsRejected()
    {
        var request = ValidRequest();
        request.Date = null;

        var errors = Validate(request);

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(ExpenseRequest.Date)));
    }

    private static ExpenseRequest ValidRequest() => new()
    {
        Amount = 10,
        Category = "Food",
        Description = "Lunch",
        Date = DateTimeOffset.Now
    };

    private static List<ValidationResult> Validate(ExpenseRequest request)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            validateAllProperties: true);
        return results;
    }
}
