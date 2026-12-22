using Dapper;
using ExpenseFlow.Models;
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseFlow.Repositories
{
    // The common CRUD is inherited from Repository<Category>.
    // This class adds an in-memory cache, because categories are read often but rarely change,
    // and protects the claims that use a category when it is renamed or deleted.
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

        // Renames a category. A claim stores the category's NAME, not its Id,
        // so the claims that use the old name must be changed too.
        public override async Task<bool> UpdateAsync(Category item)
        {
            const string updateClaims = @"UPDATE ExpenseClaims SET Category = @Name
                                          WHERE Category = (SELECT Name FROM Categories WHERE Id = @Id)";
            const string updateCategory = "UPDATE Categories SET Name = @Name WHERE Id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            // Transaction: both updates are saved, or none of them if something fails
            using var transaction = connection.BeginTransaction();
            await connection.ExecuteAsync(updateClaims, item, transaction);
            int rows = await connection.ExecuteAsync(updateCategory, item, transaction);
            transaction.Commit();

            _cache.Remove(CacheKey);
            return rows == 1;
        }

        // Deletes a category, but only if no claim uses it.
        // Returns false if it is used or does not exist.
        public override async Task<bool> DeleteAsync(int id)
        {
            const string sql = @"DELETE FROM Categories
                                 WHERE Id = @Id
                                 AND NOT EXISTS (SELECT 1 FROM ExpenseClaims
                                                 WHERE ExpenseClaims.Category = Categories.Name)";

            using var connection = CreateConnection();
            int rows = await connection.ExecuteAsync(sql, new { Id = id });

            _cache.Remove(CacheKey);
            return rows == 1;
        }

        // All categories with the number of claims in each one (for the admin portal).
        // Not cached: the numbers change with every new claim.
        public async Task<List<CategoryListItem>> GetWithClaimCountsAsync()
        {
            // LEFT JOIN also keeps the categories that have no claims (count 0)
            const string sql = @"SELECT c.Id, c.Name, COUNT(e.Id) AS ClaimCount
                                 FROM Categories c
                                 LEFT JOIN ExpenseClaims e ON e.Category = c.Name
                                 GROUP BY c.Id, c.Name
                                 ORDER BY c.Id";

            using var connection = CreateConnection();
            var items = await connection.QueryAsync<CategoryListItem>(sql);
            return items.ToList();
        }
    }
}
