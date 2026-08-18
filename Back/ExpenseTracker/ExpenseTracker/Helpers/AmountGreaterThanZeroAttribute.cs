using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Helpers
{
    public class AmountGreaterThanZeroAttribute : ValidationAttribute
    {
        public override string FormatErrorMessage(string name)
        => $"{name} should be greater than zero.";

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is decimal amount && amount <= 0)
            {
                return new ValidationResult(
                    FormatErrorMessage(validationContext.DisplayName),
                    [validationContext.MemberName ?? validationContext.DisplayName]);
            }

            return ValidationResult.Success;
        }
    }
}
