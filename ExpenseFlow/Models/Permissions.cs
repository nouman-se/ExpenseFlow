namespace ExpenseFlow.Models
{
    // The names used for claim-based and policy-based authorization.
    // Constants, so a spelling mistake is a build error and not a hidden bug.
    //
    // Careful: an Identity "claim" is a fact about a logged-in USER (a type and a value).
    // It has nothing to do with an ExpenseClaim, which is a request for money.
    public static class Permissions
    {
        // The type of our Identity claims
        public const string ClaimType = "Permission";

        // The possible values. A user can have none, one or both.
        // They are saved in the AspNetUserClaims table.
        public const string ReviewExpenses = "ReviewExpenses";
        public const string ManageBudget = "ManageBudget";
    }

    // The names of the policies (the rules). The rules themselves are in Program.cs.
    public static class Policies
    {
        public const string CanReviewExpenses = "CanReviewExpenses";
        public const string CanManageBudget = "CanManageBudget";
    }
}
