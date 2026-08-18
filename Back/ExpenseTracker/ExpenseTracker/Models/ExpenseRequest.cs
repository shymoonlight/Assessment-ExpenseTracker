using ExpenseTracker.Helpers;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class ExpenseRequest
    {
        [Required]
        [AmountGreaterThanZeroAttribute]
        public decimal Amount { get; set; }

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [DateNotInFutureAttribute]
        public DateTimeOffset? Date { get; set; }
    }
}
