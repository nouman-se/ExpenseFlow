using System.Security.Claims;
using ExpenseFlow.Data;
using ExpenseFlow.Models;
using ExpenseFlow.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseFlow.Controllers
{
    // The admin portal: only users in the "Admin" role can open these pages.
    [Authorize(Roles = DbSeeder.AdminRole)]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICategoryRepository _categories;

        // ASP.NET Core passes these in automatically (dependency injection)
        public AdminController(UserManager<ApplicationUser> userManager, ICategoryRepository categories)
        {
            _userManager = userManager;
            _categories = categories;
        }

        // GET: /Admin  (the Users page)
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderBy(u => u.FullName).ToListAsync();
            var model = new List<UserListItem>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var userClaims = await _userManager.GetClaimsAsync(user);

                model.Add(new UserListItem
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    Department = user.Department,
                    Role = roles.FirstOrDefault() ?? "No role",
                    CanReviewExpenses = HasPermission(userClaims, Permissions.ReviewExpenses),
                    CanManageBudget = HasPermission(userClaims, Permissions.ManageBudget),
                    IsLocked = await _userManager.IsLockedOutAsync(user),
                    IsCurrentUser = user.Id == _userManager.GetUserId(User)
                });
            }

            return View(model);
        }

        // POST: /Admin/ChangeAccess
        // Called by Ajax ($.post) when the Change Access form is submitted.
        [HttpPost]
        [ValidateAntiForgeryToken] // the request must come from our own form
        public async Task<IActionResult> ChangeAccess(ChangeAccessViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { message = string.Join(" ", errors) });
            }

            // Only the three roles of our app
            string[] allowedRoles = { DbSeeder.MemberRole, DbSeeder.TreasurerRole, DbSeeder.AdminRole };
            if (!allowedRoles.Contains(model.Role))
            {
                return BadRequest(new { message = "Please choose a role from the list." });
            }

            // A treasurer without any permission would see a dashboard with no buttons
            bool isTreasurer = model.Role == DbSeeder.TreasurerRole;
            if (isTreasurer && !model.CanReviewExpenses && !model.CanManageBudget)
            {
                return BadRequest(new { message = "Please give the treasurer at least one permission." });
            }

            // Admins cannot change themselves, so the app always keeps at least one admin
            if (model.Id == _userManager.GetUserId(User))
            {
                return BadRequest(new { message = "You cannot change your own access." });
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                return NotFound(new { message = "This user does not exist." });
            }

            // Role: each user has exactly one, so replace the old one if it is different
            var oldRoles = await _userManager.GetRolesAsync(user);
            if (!oldRoles.Contains(model.Role))
            {
                var result = await _userManager.AddToRoleAsync(user, model.Role);
                if (!result.Succeeded)
                {
                    return BadRequest(new { message = "The role could not be changed. Please try again." });
                }
            }
            await _userManager.RemoveFromRolesAsync(user, oldRoles.Where(r => r != model.Role));

            // Permissions (Identity claims): remove the old ones, then add the ticked ones
            var userClaims = await _userManager.GetClaimsAsync(user);
            await _userManager.RemoveClaimsAsync(user, userClaims.Where(c => c.Type == Permissions.ClaimType));

            if (isTreasurer && model.CanReviewExpenses)
            {
                await _userManager.AddClaimAsync(user, new Claim(Permissions.ClaimType, Permissions.ReviewExpenses));
            }

            if (isTreasurer && model.CanManageBudget)
            {
                await _userManager.AddClaimAsync(user, new Claim(Permissions.ClaimType, Permissions.ManageBudget));
            }

            return Json(new { message = $"The access of {user.FullName} was updated. Role: {model.Role}." });
        }

        // POST: /Admin/SetLock
        // Called by Ajax ($.post) by the Lock and Unlock buttons.
        // We lock users instead of deleting them, because their expense claims must stay.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetLock(string id, bool locked)
        {
            if (id == _userManager.GetUserId(User))
            {
                return BadRequest(new { message = "You cannot lock your own account." });
            }

            var user = await _userManager.FindByIdAsync(id ?? string.Empty);
            if (user == null)
            {
                return NotFound(new { message = "This user does not exist." });
            }

            if (locked)
            {
                // Identity's lockout, but without an end date
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

                // Makes the user's old login cookies invalid, so they are logged out
                // at the next check (every minute, see Program.cs)
                await _userManager.UpdateSecurityStampAsync(user);
            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
            }

            return Json(new { message = $"{user.FullName} was {(locked ? "locked" : "unlocked")}." });
        }

        // GET: /Admin/Categories  (the Categories page)
        public async Task<IActionResult> Categories()
        {
            return View(await _categories.GetWithClaimCountsAsync());
        }

        // POST: /Admin/SaveCategory
        // Called by Ajax ($.post) for a new category (Id = 0) and for a new name.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCategory(SaveCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { message = string.Join(" ", errors) });
            }

            string name = model.Name.Trim();

            // Two categories cannot have the same name ("Food" and "food" count as the same)
            var categories = await _categories.GetAllAsync();
            if (categories.Any(c => c.Id != model.Id && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest(new { message = $"There is already a category named {name}." });
            }

            if (model.Id == 0)
            {
                await _categories.AddAsync(new Category { Name = name });
                return Json(new { message = $"The category {name} was added." });
            }

            bool saved = await _categories.UpdateAsync(new Category { Id = model.Id, Name = name });
            if (!saved)
            {
                return NotFound(new { message = "This category does not exist any more. Please refresh the page." });
            }

            return Json(new { message = $"The category was renamed to {name}." });
        }

        // POST: /Admin/DeleteCategory
        // Called by Ajax ($.post) when the admin confirms the delete.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            // The repository only deletes a category that no claim uses
            bool deleted = await _categories.DeleteAsync(id);
            if (!deleted)
            {
                // Status 409: the request is fine, but the current data does not allow it
                return Conflict(new { message = "This category is used by claims, or was already deleted. Please refresh the page." });
            }

            return Json(new { message = "The category was deleted." });
        }

        private static bool HasPermission(IList<Claim> userClaims, string permission)
        {
            return userClaims.Any(c => c.Type == Permissions.ClaimType && c.Value == permission);
        }
    }
}
