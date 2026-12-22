using System.ComponentModel.DataAnnotations;

namespace ExpenseFlow.Models
{
    // The fields the treasurer fills in the Manage Budget form.
    public class ManageBudgetViewModel
    {
        [Required(ErrorMessage = "Please enter a budget name.")]
        [StringLength(100, ErrorMessage = "The name can have at most 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 1000000000, ErrorMessage = "The total must be between 1 and 1,000,000,000.")]
        public decimal TotalAmount { get; set; }
    }
}
