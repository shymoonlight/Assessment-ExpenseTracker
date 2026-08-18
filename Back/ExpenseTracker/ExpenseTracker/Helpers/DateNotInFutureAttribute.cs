using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Helpers
{
    public class DateNotInFutureAttribute : ValidationAttribute
    {
        public override string FormatErrorMessage(string name)
        => $"{name} should not be a future date.";

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTimeOffset dateValue && dateValue.Date > DateTimeOffset.Now.Date)
            {
                return new ValidationResult(
                    FormatErrorMessage(validationContext.DisplayName),
                    [validationContext.MemberName ?? validationContext.DisplayName]);
            }

            return ValidationResult.Success;
        }
    }

}
