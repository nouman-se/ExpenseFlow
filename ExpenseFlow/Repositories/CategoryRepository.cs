using ExpenseFlow.Models;

namespace ExpenseFlow.Repositories
{
    // Everything is inherited from Repository<Category>.
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(IConfiguration configuration)
            : base(configuration, "Categories")
        {
        }
    }
}
