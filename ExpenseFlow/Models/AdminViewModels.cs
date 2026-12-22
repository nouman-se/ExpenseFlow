using System.ComponentModel.DataAnnotations;

namespace ExpenseFlow.Models
{
    // One row of the table on the admin's Users page
    public class UserListItem
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Department { get; set; }
        public string Role { get; set; } = string.Empty;

        // Only used by treasurers
        public bool CanReviewExpenses { get; set; }
        public bool CanManageBudget { get; set; }

        public bool IsLocked { get; set; }

        // True for the admin who is looking at the page
        public bool IsCurrentUser { get; set; }
    }

    // What the "Change Access" form sends to the server
    public class ChangeAccessViewModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a role.")]
        public string Role { get; set; } = string.Empty;

        public bool CanReviewExpenses { get; set; }
        public bool CanManageBudget { get; set; }
    }

    // One row of the table on the admin's Categories page
    public class CategoryListItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // How many expense claims use this category
        public int ClaimCount { get; set; }
    }

    // What the category form sends to the server. Id is 0 for a new category.
    public class SaveCategoryViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a name.")]
        [StringLength(50, ErrorMessage = "The name can have at most 50 characters.")]
        public string Name { get; set; } = string.Empty;
    }
}
