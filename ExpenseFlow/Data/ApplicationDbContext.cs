using ExpenseFlow.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExpenseFlow.Data
{
    // The bridge between our C# classes and the SQL Server database.
    // <ApplicationUser> = use our user type (with FullName) for the Users table.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Each DbSet becomes a table in the database.
        public DbSet<ExpenseClaim> ExpenseClaims { get; set; }
        public DbSet<Budget> Budgets { get; set; }
    }
}