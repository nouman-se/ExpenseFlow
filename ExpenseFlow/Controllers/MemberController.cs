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
        private readonly ICategoryRepository _categories;
        private readonly UserManager<ApplicationUser> _userManager;

        // ASP.NET Core passes these in automatically (dependency injection)
        public MemberController(
            IExpenseClaimRepository claims,
            ICategoryRepository categories,
            UserManager<ApplicationUser> userManager)
        {
            _claims = claims;
            _categories = categories;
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

        // GET: /Member/Categories
        // Called by Ajax ($.get). Returns data (JSON), not a page.
        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var categories = await _categories.GetAllAsync();
            return Json(categories);
        }

        // POST: /Member/Create
        // Called by Ajax ($.post) when the New Claim form is submitted.
        [HttpPost]
        [ValidateAntiForgeryToken] // the request must come from our own form
        public async Task<IActionResult> Create(NewClaimViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            // The browser checks the form too, but that can be bypassed,
            // so the server always checks again.
            if (model.ExpenseDate < DateTime.Today.AddYears(-1) || model.ExpenseDate > DateTime.Today)
            {
                ModelState.AddModelError("ExpenseDate", "The expense date must be within the last year and not in the future.");
            }

            var categories = await _categories.GetAllAsync();
            if (!string.IsNullOrEmpty(model.Category) && !categories.Any(c => c.Name == model.Category))
            {
                ModelState.AddModelError("Category", "Please choose a category from the list.");
            }

            if (!ModelState.IsValid)
            {
                // Status 400: jQuery runs .fail() and shows this message
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { message = string.Join(" ", errors) });
            }

            var claim = new ExpenseClaim
            {
                Title = model.Title,
                Category = model.Category,
                Amount = model.Amount,
                ExpenseDate = model.ExpenseDate,
                Description = model.Description,
                Status = ClaimStatus.Pending, // a new claim always starts as Pending
                UserId = user.Id              // the logged-in member, never from the form
            };
            claim.Id = await _claims.AddAsync(claim);

            // Status 200: jQuery runs .done()
            return Json(new { message = $"Claim {claim.DisplayId} was submitted." });
        }
    }
}