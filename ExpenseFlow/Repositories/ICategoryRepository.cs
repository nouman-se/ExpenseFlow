using ExpenseFlow.Models;

namespace ExpenseFlow.Repositories
{
    // The common actions from IRepository, plus one query for the admin portal.
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<List<CategoryListItem>> GetWithClaimCountsAsync();
    }
}
