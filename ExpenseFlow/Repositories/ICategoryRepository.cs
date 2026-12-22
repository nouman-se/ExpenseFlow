using ExpenseFlow.Models;

namespace ExpenseFlow.Repositories
{
    // Categories only need the common actions from IRepository.
    public interface ICategoryRepository : IRepository<Category>
    {
    }
}
