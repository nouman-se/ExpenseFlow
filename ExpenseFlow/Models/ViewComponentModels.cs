namespace ExpenseFlow.Models
{
    // The data that each view component passes to its own view.

    // Data for the sidebar (Views/Shared/Components/Sidebar/Default.cshtml)
    public class SidebarViewModel
    {
        public string DisplayName { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        // Which link to highlight
        public bool OnDashboard { get; set; }
        public bool OnCategories { get; set; }
        public bool OnProfile { get; set; }
    }

    // Data for the budget panels (Views/Shared/Components/BudgetSummary/Default.cshtml)
    public class BudgetSummaryViewModel
    {
        public decimal TotalBudget { get; set; }
        public decimal ApprovedTotal { get; set; }

        // Remaining Budget = Total Budget - Total Approved Claims
        public decimal RemainingBudget => TotalBudget - ApprovedTotal;

        // Percentage of the budget used by approved claims (for the ring)
        public int UsedPercent { get; set; }

        public int PendingCount { get; set; }
        public decimal PendingAmount { get; set; }
    }
}
