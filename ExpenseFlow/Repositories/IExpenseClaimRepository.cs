using ExpenseFlow.Models;

namespace ExpenseFlow.Repositories
{
    // The common actions from IRepository, plus the ones only expense claims need.
    // Controllers will only know this interface, not the SQL behind it.
    public interface IExpenseClaimRepository : IRepository<ExpenseClaim>
    {
        Task<List<ExpenseClaim>> GetByUserAsync(string userId);
        Task<List<ExpenseClaim>> GetPendingAsync();
        Task<decimal> GetApprovedTotalAsync();
        Task<bool> ReviewAsync(int id, ClaimStatus status, string? reviewNote);
    }
}
