using ExpenseFlow.Models;

namespace ExpenseFlow.Repositories
{
    // The list of things we can do with categories.
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
    }
}