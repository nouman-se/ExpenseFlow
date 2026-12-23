using System.Text.Json;
using ExpenseFlow.Hubs;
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
        private readonly ClaimNotifier _notifier;

        // ASP.NET Core passes these in automatically (dependency injection)
        public MemberController(
            IExpenseClaimRepository claims,
            ICategoryRepository categories,
            UserManager<ApplicationUser> userManager,
            ClaimNotifier notifier)
        {
            _claims = claims;
            _categories = categories;
            _userManager = userManager;
            _notifier = notifier;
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

            // The claim is in the database now, so the draft is not needed any more
            HttpContext.Session.Remove(DraftKey);

            // Tell the treasurers right away (SignalR)
            await _notifier.NewClaimAsync(claim, user.FullName);

            // Status 200: jQuery runs .done()
            return Json(new { message = $"Claim {claim.DisplayId} was submitted." });
        }

        // The name of the draft inside the session. The user's ID is part of it, so if
        // two members use the same browser, they never see each other's draft.
        private string DraftKey => "ClaimDraft-" + _userManager.GetUserId(User);

        // GET: /Member/Draft
        // Called by Ajax ($.get) when the New Claim form opens.
        [HttpGet]
        public IActionResult Draft()
        {
            // A session stores text, so the draft is saved as JSON and turned back into an object
            string? json = HttpContext.Session.GetString(DraftKey);
            if (json == null)
            {
                return Json(null); // no draft
            }

            return Json(JsonSerializer.Deserialize<ClaimDraft>(json));
        }

        // POST: /Member/SaveDraft
        // Called by Ajax ($.post) while the New Claim form is being filled in.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveDraft(ClaimDraft draft)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // a text is too long
            }

            if (draft.IsEmpty())
            {
                HttpContext.Session.Remove(DraftKey);
            }
            else
            {
                HttpContext.Session.SetString(DraftKey, JsonSerializer.Serialize(draft));
            }

            return Ok();
        }
    }
}
