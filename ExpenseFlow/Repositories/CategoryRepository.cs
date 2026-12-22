using ExpenseFlow.Models;
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseFlow.Repositories
{
    // The common CRUD is inherited from Repository<Category>.
    // This class adds an in-memory cache, because categories are read often but rarely change.
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        // The name (key) under which the list is stored in the cache
        private const string CacheKey = "categories";

        private readonly IMemoryCache _cache;
        private readonly ILogger<CategoryRepository> _logger;

        public CategoryRepository(
            IConfiguration configuration,
            IMemoryCache cache,
            ILogger<CategoryRepository> logger)
            : base(configuration, "Categories")
        {
            _cache = cache;
            _logger = logger;
        }

        // READ: from the cache if the list is there, otherwise from the database
        public override async Task<List<Category>> GetAllAsync()
        {
            if (_cache.TryGetValue(CacheKey, out List<Category>? saved) && saved != null)
            {
                _logger.LogInformation("Categories came from the CACHE");
                return saved;
            }

            var categories = await base.GetAllAsync();
            _logger.LogInformation("Categories came from the DATABASE");

            // Keep the list in memory for 30 minutes
            _cache.Set(CacheKey, categories, TimeSpan.FromMinutes(30));
            return categories;
        }

        // After any change the saved list is old, so remove it.
        // The next GetAllAsync() then reads the new list from the database.
        public override async Task<int> AddAsync(Category item)
        {
            int id = await base.AddAsync(item);
            _cache.Remove(CacheKey);
            return id;
        }

        public override async Task<bool> UpdateAsync(Category item)
        {
            bool updated = await base.UpdateAsync(item);
            _cache.Remove(CacheKey);
            return updated;
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            bool deleted = await base.DeleteAsync(id);
            _cache.Remove(CacheKey);
            return deleted;
        }
    }
}
