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
}
