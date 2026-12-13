namespace ExpenseFlow.Models
{
    // A "view model" carries exactly the data one page needs,
    // already calculated by the controller, so the view only displays it.

    // Data for the Member dashboard (Views/Member/Index.cshtml)
    public class MemberDashboardViewModel
    {
        public string FullName { get; set; } = string.Empty;

        public int TotalClaims { get; set; }
        public decimal TotalAmount { get; set; }

        public int PendingCount { get; set; }
        public decimal PendingAmount { get; set; }

        public int ApprovedCount { get; set; }
        public decimal ApprovedAmount { get; set; }

        public int RejectedCount { get; set; }
        public decimal RejectedAmount { get; set; }

        // The member's own claims, newest first
        public List<ExpenseClaim> Claims { get; set; } = new();
    }

    // Data for the Treasurer dashboard (Views/Treasurer/Index.cshtml)
    public class TreasurerDashboardViewModel
    {
        public string BudgetName { get; set; } = string.Empty;
        public decimal TotalBudget { get; set; }
        public decimal ApprovedTotal { get; set; }

        // Remaining Budget = Total Budget - Total Approved Claims
        public decimal RemainingBudget => TotalBudget - ApprovedTotal;

        // Percentage of the budget used by approved claims (for the progress bar)
        public int UsedPercent { get; set; }

        public int PendingCount { get; set; }
        public decimal PendingAmount { get; set; }

        // Claims waiting for the treasurer's review, newest first
        public List<ExpenseClaim> PendingClaims { get; set; } = new();
    }
}