using ExpenseFlow.Models;
using ExpenseFlow.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseFlow.Controllers
{
    // Only users in the "Treasurer" role can open these pages.
    [Authorize(Roles = "Treasurer")]
    public class TreasurerController : Controller
    {
        private readonly IExpenseClaimRepository _claims;
        private readonly IBudgetRepository _budgets;

        // ASP.NET Core passes these in automatically (dependency injection)
        public TreasurerController(IExpenseClaimRepository claims, IBudgetRepository budgets)
        {
            _claims = claims;
            _budgets = budgets;
        }

        // GET: /Treasurer  (the Treasurer dashboard)
        public async Task<IActionResult> Index()
        {
            // The organization's budget (there is one row, created by the seeder)
            var budget = await _budgets.GetAsync();
            decimal totalBudget = budget?.TotalAmount ?? 0;

            // Total of all APPROVED claims, from every member.
            // Pending and rejected claims are not deducted from the budget.
            decimal approvedTotal = await _claims.GetApprovedTotalAsync();

            // Claims waiting for review, with the member who submitted them
            var pendingClaims = await _claims.GetPendingAsync();

            var model = new TreasurerDashboardViewModel
            {
                BudgetName = budget?.Name ?? "No budget set",
                TotalBudget = totalBudget,
                ApprovedTotal = approvedTotal,
                UsedPercent = totalBudget > 0
                    ? (int)Math.Round(approvedTotal / totalBudget * 100)
                    : 0,
                PendingCount = pendingClaims.Count,
                PendingAmount = pendingClaims.Sum(c => c.Amount),
                PendingClaims = pendingClaims
            };

            return View(model);
        }

        // POST: /Treasurer/Review
        // Called by Ajax ($.ajax) when the treasurer approves or rejects a claim.
        [HttpPost]
        [ValidateAntiForgeryToken] // the request must come from our own form
        public async Task<IActionResult> Review(int id, bool approve, string? reviewNote)
        {
            reviewNote = reviewNote?.Trim();

            // A member must always know why a claim was rejected
            if (!approve && string.IsNullOrEmpty(reviewNote))
            {
                return BadRequest(new { message = "Please write a reason for rejecting this claim." });
            }

            if (reviewNote?.Length > 300)
            {
                return BadRequest(new { message = "The note can have at most 300 characters." });
            }

            // A claim can only be approved if the remaining budget covers it
            if (approve)
            {
                var claim = await _claims.GetByIdAsync(id);
                var budget = await _budgets.GetAsync();
                decimal remaining = (budget?.TotalAmount ?? 0) - await _claims.GetApprovedTotalAsync();

                // Already reviewed claims are handled by ReviewAsync below
                if (claim != null && claim.Status == ClaimStatus.Pending && claim.Amount > remaining)
                {
                    return BadRequest(new
                    {
                        message = $"This claim is PKR {claim.Amount:N0}, but only PKR {remaining:N0} of the budget remains."
                    });
                }
            }

            // The note is optional when approving
            if (string.IsNullOrEmpty(reviewNote))
            {
                reviewNote = "Approved by treasurer";
            }

            var status = approve ? ClaimStatus.Approved : ClaimStatus.Rejected;
            bool saved = await _claims.ReviewAsync(id, status, reviewNote);

            if (!saved)
            {
                // Status 409: the claim is not Pending any more (or does not exist)
                return Conflict(new { message = "This claim was already reviewed. Please refresh the page." });
            }

            return Json(new { message = $"Claim EF-{100 + id} was {status.ToString().ToLower()}." });
        }

        // GET: /Treasurer/GetBudget
        // Called by Ajax ($.get) to fill the Manage Budget form with the current values.
        [HttpGet]
        public async Task<IActionResult> GetBudget()
        {
            var budget = await _budgets.GetAsync();
            if (budget == null)
            {
                return NotFound(new { message = "No budget was found." });
            }

            return Json(new { name = budget.Name, totalAmount = budget.TotalAmount });
        }

        // POST: /Treasurer/UpdateBudget
        // Called by Ajax ($.post) when the Manage Budget form is submitted.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBudget(ManageBudgetViewModel model)
        {
            // The money already approved cannot be taken back,
            // so the new total must at least cover it.
            decimal approvedTotal = await _claims.GetApprovedTotalAsync();
            if (model.TotalAmount >= 1 && model.TotalAmount < approvedTotal)
            {
                ModelState.AddModelError("TotalAmount",
                    $"The total cannot be less than the PKR {approvedTotal:N0} already approved.");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { message = string.Join(" ", errors) });
            }

            var budget = await _budgets.GetAsync();
            if (budget == null)
            {
                return NotFound(new { message = "No budget was found." });
            }

            budget.Name = model.Name;
            budget.TotalAmount = model.TotalAmount;
            await _budgets.UpdateAsync(budget);

            return Json(new { message = "The budget was updated.", name = budget.Name });
        }
    }
}