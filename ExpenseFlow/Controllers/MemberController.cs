using ExpenseFlow.Models;
using ExpenseFlow.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseFlow.Controllers
{
    // Only logged-in users in the "Member" role can open these pages.
    // Anyone else is sent to the Login page (or "Access denied").
    [Authorize(Roles = "Member")]
    public class MemberController : Controller
    {
        private readonly IExpenseClaimRepository _claims;
        private readonly UserManager<ApplicationUser> _userManager;

        // ASP.NET Core passes these in automatically (dependency injection)
        public MemberController(IExpenseClaimRepository claims, UserManager<ApplicationUser> userManager)
        {
            _claims = claims;
            _userManager = userManager;
        }

        // GET: /Member  (the Member dashboard)
        public async Task<IActionResult> Index()
        {
            // Who is logged in?
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge(); // not logged in -> go to Login
            }

            // Only THIS member's claims, newest first
            var claims = await _claims.GetByUserAsync(user.Id);

            // Calculate the summary cards from the real data
            var model = new MemberDashboardViewModel
            {
                FullName = user.FullName,
                Claims = claims,

                TotalClaims = claims.Count,
                TotalAmount = claims.Sum(c => c.Amount),

                PendingCount = claims.Count(c => c.Status == ClaimStatus.Pending),
                PendingAmount = claims.Where(c => c.Status == ClaimStatus.Pending).Sum(c => c.Amount),

                ApprovedCount = claims.Count(c => c.Status == ClaimStatus.Approved),
                ApprovedAmount = claims.Where(c => c.Status == ClaimStatus.Approved).Sum(c => c.Amount),

                RejectedCount = claims.Count(c => c.Status == ClaimStatus.Rejected),
                RejectedAmount = claims.Where(c => c.Status == ClaimStatus.Rejected).Sum(c => c.Amount)
            };

            return View(model);
        }
    }
}