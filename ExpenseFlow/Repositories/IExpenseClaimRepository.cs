using ExpenseFlow.Models;

namespace ExpenseFlow.Repositories
{
    // The list of things we can do with expense claims.
    // Controllers will only know this interface, not the SQL behind it.
    public interface IExpenseClaimRepository
    {
        Task<List<ExpenseClaim>> GetByUserAsync(string userId);
        Task<List<ExpenseClaim>> GetPendingAsync();
        Task<ExpenseClaim?> GetByIdAsync(int id);
        Task<decimal> GetApprovedTotalAsync();
        Task<int> AddAsync(ExpenseClaim claim);
        Task<bool> ReviewAsync(int id, ClaimStatus status, string? reviewNote);
    }
}