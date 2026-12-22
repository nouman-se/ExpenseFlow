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
    }
}