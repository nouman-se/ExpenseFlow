using ExpenseFlow.Data;
using ExpenseFlow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseFlow.Controllers
{
    // Only logged-in users in the "Member" role can open these pages.
    // Anyone else is sent to the Login page (or "Access denied").
    [Authorize(Roles = "Member")]
    public class MemberController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        // ASP.NET Core passes these in automatically (dependency injection)
        public MemberController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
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
            var claims = await _context.ExpenseClaims
                .Where(c => c.UserId == user.Id)
                .OrderByDescending(c => c.Id)
                .ToListAsync();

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