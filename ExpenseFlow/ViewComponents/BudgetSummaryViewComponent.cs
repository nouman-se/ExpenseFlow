using ExpenseFlow.Models;
using ExpenseFlow.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseFlow.ViewComponents
{
    // The two budget panels on the Treasurer dashboard: the budget ring
    // and "If you approve everything". Any page can show them by calling this component.
    // Its view: Views/Shared/Components/BudgetSummary/Default.cshtml
    public class BudgetSummaryViewComponent : ViewComponent
    {
        private readonly IBudgetRepository _budgets;
        private readonly IExpenseClaimRepository _claims;

        // Dependency injection works here exactly as in a controller
        public BudgetSummaryViewComponent(IBudgetRepository budgets, IExpenseClaimRepository claims)
        {
            _budgets = budgets;
            _claims = claims;
        }

        // The page passes in the pending numbers, because it has already loaded
        // the pending claims for its table. The component gets the rest itself.
        public async Task<IViewComponentResult> InvokeAsync(int pendingCount, decimal pendingAmount)
        {
            // The organization's budget (there is one row, created by the seeder)
            var budget = await _budgets.GetAsync();
            decimal totalBudget = budget?.TotalAmount ?? 0;

            // Total of all APPROVED claims, from every member.
            // Pending and rejected claims are not deducted from the budget.
            decimal approvedTotal = await _claims.GetApprovedTotalAsync();

            var model = new BudgetSummaryViewModel
            {
                TotalBudget = totalBudget,
                ApprovedTotal = approvedTotal,
                UsedPercent = totalBudget > 0
                    ? (int)Math.Round(approvedTotal / totalBudget * 100)
                    : 0,
                PendingCount = pendingCount,
                PendingAmount = pendingAmount
            };

            return View(model); // looks for Default.cshtml
        }
    }
}
