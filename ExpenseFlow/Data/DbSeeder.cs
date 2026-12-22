using System.Security.Claims;
using ExpenseFlow.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseFlow.Data
{
    // Fills the database with the roles, demo accounts and D1 sample data.
    // It runs at every app start but only adds what is missing,
    // so running it many times is safe (no duplicates).
    public static class DbSeeder
    {
        public const string MemberRole = "Member";
        public const string TreasurerRole = "Treasurer";
        public const string AdminRole = "Admin";

        public static async Task SeedAsync(IServiceProvider services)
        {
            // Ask ASP.NET Core for the objects we need (dependency injection)
            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // 0. Create the database / apply migrations if needed (so a fresh clone just runs)
            await context.Database.MigrateAsync();

            // 1. Roles
            foreach (var role in new[] { MemberRole, TreasurerRole, AdminRole })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Demo accounts with their roles and permissions.
            // This runs only while the app has no admin yet. After that, the admin decides
            // about roles and permissions, and a restart must not undo those decisions.
            var admins = await userManager.GetUsersInRoleAsync(AdminRole);
            if (admins.Count == 0)
            {
                var treasurer = await CreateUserAsync(userManager, "treasurer@expenseflow.com", "Society Treasurer", "Treasurer@123", TreasurerRole);
                var assistant = await CreateUserAsync(userManager, "assistant@expenseflow.com", "Assistant Treasurer", "Treasurer@123", TreasurerRole);
                await CreateUserAsync(userManager, "nouman@expenseflow.com", "Muhammad Nouman", "Member@123", MemberRole);
                await CreateUserAsync(userManager, "ayesha@expenseflow.com", "Ayesha Khan", "Member@123", MemberRole);

                // Permissions (Identity claims). Both users have the Treasurer role,
                // but the assistant can only review expenses, not change the budget.
                await AddPermissionAsync(userManager, treasurer, Permissions.ReviewExpenses);
                await AddPermissionAsync(userManager, treasurer, Permissions.ManageBudget);
                await AddPermissionAsync(userManager, assistant, Permissions.ReviewExpenses);

                // The admin comes last: if something above fails, the next start tries again
                await CreateUserAsync(userManager, "admin@expenseflow.com", "System Admin", "Admin@123", AdminRole);
            }

            // 3. Budget (same figure as D1)
            if (!await context.Budgets.AnyAsync())
            {
                context.Budgets.Add(new Budget
                {
                    Name = "Society Budget 2026-27",
                    TotalAmount = 100000
                });
                await context.SaveChangesAsync();
            }

            // 4. Expense claims (same sample data as D1)
            var nouman = await userManager.FindByEmailAsync("nouman@expenseflow.com");
            var ayesha = await userManager.FindByEmailAsync("ayesha@expenseflow.com");
            if (nouman != null && ayesha != null && !await context.ExpenseClaims.AnyAsync())
            {
                var claims = new List<ExpenseClaim>
                {
                    // Muhammad Nouman: 4 claims, PKR 12,000 (matches D1 member dashboard)
                    new ExpenseClaim { Title = "Local transport", Category = "Travel", Amount = 1000,
                        ExpenseDate = new DateTime(2026, 11, 4), Description = "Travel to the venue for event setup.",
                        Status = ClaimStatus.Rejected, ReviewNote = "Trip purpose was not explained.", UserId = nouman.Id },

                    new ExpenseClaim { Title = "Workshop supplies", Category = "Materials", Amount = 6000,
                        ExpenseDate = new DateTime(2026, 11, 6), Description = "Supplies for the society workshop.",
                        Status = ClaimStatus.Approved, ReviewNote = "Approved by treasurer", UserId = nouman.Id },

                    new ExpenseClaim { Title = "Poster printing", Category = "Printing", Amount = 1500,
                        ExpenseDate = new DateTime(2026, 11, 8), Description = "Promotional posters for the society event.",
                        Status = ClaimStatus.Pending, UserId = nouman.Id },

                    new ExpenseClaim { Title = "Event refreshments", Category = "Food", Amount = 3500,
                        ExpenseDate = new DateTime(2026, 11, 9), Description = "Refreshments for event volunteers.",
                        Status = ClaimStatus.Pending, UserId = nouman.Id },

                    // Ayesha Khan: 1 pending + 2 approved, so the organization totals match D1
                    // (approved PKR 25,000 in total, 3 pending claims worth PKR 7,500)
                    new ExpenseClaim { Title = "Seminar stationery", Category = "Materials", Amount = 2500,
                        ExpenseDate = new DateTime(2026, 11, 10), Description = "Notebooks and pens for participants.",
                        Status = ClaimStatus.Pending, UserId = ayesha.Id },

                    new ExpenseClaim { Title = "Sound system rental", Category = "Equipment", Amount = 12000,
                        ExpenseDate = new DateTime(2026, 11, 2), Description = "Speakers and microphones for the annual event.",
                        Status = ClaimStatus.Approved, ReviewNote = "Approved by treasurer", UserId = ayesha.Id },

                    new ExpenseClaim { Title = "Guest speaker travel", Category = "Travel", Amount = 7000,
                        ExpenseDate = new DateTime(2026, 11, 3), Description = "Return travel for the guest speaker.",
                        Status = ClaimStatus.Approved, ReviewNote = "Approved by treasurer", UserId = ayesha.Id }
                };

                // Save one at a time so the IDs (EF-101, EF-102, ...) follow this order
                foreach (var claim in claims)
                {
                    context.ExpenseClaims.Add(claim);
                    await context.SaveChangesAsync();
                }
            }
        }

        // Creates a user if the email does not exist yet, and puts them in a role.
        private static async Task<ApplicationUser> CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string email, string fullName, string password, string role)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Could not create {email}: {errors}");
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }

            return user;
        }

        // Gives a user one permission, unless they already have it.
        // It is saved as a row in the AspNetUserClaims table.
        private static async Task AddPermissionAsync(
            UserManager<ApplicationUser> userManager, ApplicationUser user, string permission)
        {
            var userClaims = await userManager.GetClaimsAsync(user);

            if (!userClaims.Any(c => c.Type == Permissions.ClaimType && c.Value == permission))
            {
                await userManager.AddClaimAsync(user, new Claim(Permissions.ClaimType, permission));
            }
        }
    }
}
