using ExpenseFlow.Models;

namespace ExpenseFlow.Repositories
{
    // The common actions from IRepository, plus one that only the budget needs.
    public interface IBudgetRepository : IRepository<Budget>
    {
        Task<Budget?> GetAsync();
    }
}
