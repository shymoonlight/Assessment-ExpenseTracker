using ExpenseTracker.Models;
using ExpenseTracker.Services;
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IExpenseService, ExpenseService>();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
    };
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var expensesApi = app.MapGroup("/api/expenses")
    .WithTags("Expenses");

expensesApi.MapPost("",
    (ExpenseRequest request, IExpenseService expenseService) =>
    {
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(request);

        if (!Validator.TryValidateObject(
            request,
            context,
            validationResults,
            validateAllProperties: true))
        {
            return Results.ValidationProblem(ToErrorDictionary(validationResults));
        }

        var expense = expenseService.Create(request);
        return Results.Created($"/api/expenses/{expense.Id}", expense);
    })
    .WithName("CreateExpense")
    .Produces<Expense>(StatusCodes.Status201Created)
    .ProducesValidationProblem();

expensesApi.MapGet("",
    (string? category, DateTimeOffset? from, DateTimeOffset? to, IExpenseService expenseService) =>
    {
        if (from > to)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["dateRange"] = ["The 'from' date must be earlier than or equal to the 'to' date."]
            });
        }

        return Results.Ok(expenseService.GetExpenses(category, from, to));
    })
    .WithName("GetExpenses")
    .Produces<IReadOnlyCollection<Expense>>()
    .ProducesValidationProblem();

expensesApi.MapDelete("/{id:int}",
    (int id, IExpenseService expenseService) =>
        expenseService.Delete(id) ? Results.NoContent() : Results.NotFound())
    .WithName("DeleteExpense")
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status404NotFound);

expensesApi.MapGet("/summary",
    (IExpenseService expenseService) => Results.Ok(expenseService.GetSummary()))
    .WithName("GetExpenseSummary")
    .Produces<ExpenseSummary>();

app.Run();

static Dictionary<string, string[]> ToErrorDictionary(
    IEnumerable<ValidationResult> validationResults)
{
    return validationResults
        .SelectMany(
            result => result.MemberNames.DefaultIfEmpty(string.Empty),
            (result, memberName) => new
            {
                MemberName = memberName,
                ErrorMessage = result.ErrorMessage ?? "Invalid value."
            })
        .GroupBy(error => error.MemberName)
        .ToDictionary(
            group => group.Key,
            group => group.Select(error => error.ErrorMessage).ToArray());
}
