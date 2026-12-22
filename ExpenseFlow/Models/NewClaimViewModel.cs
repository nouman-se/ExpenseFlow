using System.ComponentModel.DataAnnotations;

namespace ExpenseFlow.Models
{
    // Only the fields a member is allowed to fill in the New Claim form.
    // Status and UserId are NOT here, so nobody can send a fake "Approved" claim.
    public class NewClaimViewModel
    {
        [Required(ErrorMessage = "Please enter a title.")]
        [StringLength(100, ErrorMessage = "The title can have at most 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a category.")]
        public string Category { get; set; } = string.Empty;

        [Range(1, 10000000, ErrorMessage = "The amount must be between 1 and 10,000,000.")]
        public decimal Amount { get; set; }

        [DataType(DataType.Date)]
        public DateTime ExpenseDate { get; set; }

        [StringLength(500, ErrorMessage = "The description can have at most 500 characters.")]
        public string? Description { get; set; }
    }
}
