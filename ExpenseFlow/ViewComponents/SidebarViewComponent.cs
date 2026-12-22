using ExpenseFlow.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseFlow.ViewComponents
{
    // The sidebar of every logged-in page. The layout calls it, so no controller
    // has to load the user's name and role for each page.
    // Its view: Views/Shared/Components/Sidebar/Default.cshtml
    public class SidebarViewComponent : ViewComponent
    {
        private readonly UserManager<ApplicationUser> _userManager;

        // Dependency injection works here exactly as in a controller
        public SidebarViewComponent(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // ASP.NET Core runs this method when a page calls the component
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Load the logged-in user's record from the database
            var user = await _userManager.GetUserAsync(HttpContext.User);

            // Show the full name; fall back to the email if no name was saved
            var displayName = string.IsNullOrWhiteSpace(user?.FullName)
                ? User.Identity?.Name ?? "User"
                : user.FullName;

            // First letters of the first two names: "Ayesha Khan" becomes "AK"
            var names = displayName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var initials = string.Concat(names.Take(2).Select(n => n[0]));

            var role = User.IsInRole("Treasurer") ? "Treasurer"
                     : User.IsInRole("Member") ? "Member"
                     : "";

            var model = new SidebarViewModel
            {
                DisplayName = displayName,
                Initials = initials,
                Role = role,

                // Used to highlight the link of the page we are on
                OnDashboard = role != "" && RouteData.Values["controller"] as string == role,
                OnProfile = RouteData.Values["page"] as string == "/Account/Profile"
            };

            return View(model); // looks for Default.cshtml
        }
    }
}
