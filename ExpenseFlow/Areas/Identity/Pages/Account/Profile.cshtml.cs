using System.ComponentModel.DataAnnotations;
using ExpenseFlow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpenseFlow.Areas.Identity.Pages.Account
{
    // My Profile: any logged-in user can see their account
    // and change their own full name and department.
    [Authorize]
    public class ProfileModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        // ASP.NET Core passes this in automatically (dependency injection)
        public ProfileModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // Shown on the page but not editable
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        // TempData survives one redirect, so the message shows once after saving
        [TempData]
        public string? StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        // The data the form sends to the server
        public class InputModel
        {
            [Required]
            [StringLength(100)]
            [Display(Name = "Full name")]
            public string FullName { get; set; } = string.Empty;

            [Required]
            [StringLength(100)]
            [Display(Name = "Department")]
            public string Department { get; set; } = string.Empty;
        }

        // GET: open the page with the current values filled in
        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge(); // not logged in -> go to Login
            }

            await LoadAccountDetailsAsync(user);
            Input.FullName = user.FullName;
            Input.Department = user.Department ?? string.Empty; // older accounts have none
            return Page();
        }

        // POST: save the changes
        public async Task<IActionResult> OnPostAsync()
        {
            // Always the logged-in user, never an id from the form,
            // so nobody can edit another person's profile.
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (ModelState.IsValid)
            {
                user.FullName = Input.FullName.Trim();
                user.Department = Input.Department.Trim();

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    StatusMessage = "Your profile was updated.";
                    return RedirectToPage(); // reload, so refreshing does not save twice
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // Something was wrong: show the form again with the errors
            await LoadAccountDetailsAsync(user);
            return Page();
        }

        // Fills the read-only part of the page
        private async Task LoadAccountDetailsAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            Email = user.Email ?? string.Empty;
            Role = string.Join(", ", roles);
        }
    }
}
