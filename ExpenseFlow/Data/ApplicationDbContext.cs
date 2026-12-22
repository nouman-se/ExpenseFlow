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
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Keep this line: Identity sets up its own tables here
            base.OnModelCreating(builder);

            // Starting rows, inserted by the migration
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Travel" },
                new Category { Id = 2, Name = "Materials" },
                new Category { Id = 3, Name = "Printing" },
                new Category { Id = 4, Name = "Food" },
                new Category { Id = 5, Name = "Equipment" },
                new Category { Id = 6, Name = "Other" }
            );
        }
    }
}