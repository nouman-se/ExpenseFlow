using Microsoft.AspNetCore.Identity;

namespace ExpenseFlow.Models
{
    // Our own user type: everything IdentityUser has (email, password hash, ...)
    // plus the member's full name shown on the dashboards.
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}