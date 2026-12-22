using ExpenseFlow.Models;

namespace ExpenseFlow.Repositories
{
    // The list of things we can do with the budget.
    public interface IBudgetRepository
    {
        Task<Budget?> GetAsync();
        Task<bool> UpdateAsync(Budget budget);
    }
}