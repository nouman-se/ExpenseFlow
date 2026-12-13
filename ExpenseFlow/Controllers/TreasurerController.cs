using ExpenseFlow.Data;
using ExpenseFlow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseFlow.Controllers
{
    // Only users in the "Treasurer" role can open these pages.
    [Authorize(Roles = "Treasurer")]
    public class TreasurerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TreasurerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Treasurer  (the Treasurer dashboard)
        public async Task<IActionResult> Index()
        {
            // The organization's budget (there is one row, created by the seeder)
            var budget = await _context.Budgets.FirstOrDefaultAsync();
            decimal totalBudget = budget?.TotalAmount ?? 0;

            // Total of all APPROVED claims, from every member.
            // Pending and rejected claims are not deducted from the budget.
            decimal approvedTotal = await _context.ExpenseClaims
                .Where(c => c.Status == ClaimStatus.Approved)
                .SumAsync(c => c.Amount);

            // Claims waiting for review, with the member who submitted them
            var pendingClaims = await _context.ExpenseClaims
                .Include(c => c.User)
                .Where(c => c.Status == ClaimStatus.Pending)
                .OrderByDescending(c => c.Id)
                .ToListAsync();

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