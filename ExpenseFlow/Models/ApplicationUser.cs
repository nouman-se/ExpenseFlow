using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ExpenseFlow.Models
{
    // Our own user type: everything IdentityUser has (email, password hash, ...)
    // plus the extra details our app needs.
    public class ApplicationUser : IdentityUser
    {
        // Shown on the dashboards and in the navbar
        public string FullName { get; set; } = string.Empty;

        // The department or team the user works in, e.g. "Finance".
        // The ? makes it optional in the database, because accounts
        // created before this field existed have no department.
        [StringLength(100)]
        public string? Department { get; set; }
    }
}
