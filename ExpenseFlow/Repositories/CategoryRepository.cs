using Dapper;
using ExpenseFlow.Models;
using Microsoft.Data.SqlClient;

namespace ExpenseFlow.Repositories
{
    // Runs the SQL for categories using Dapper.
    public class CategoryRepository : ICategoryRepository
    {
        private readonly string _connectionString;

        public CategoryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        // All categories for the New Claim dropdown ("Other" stays last)
        public async Task<List<Category>> GetAllAsync()
        {
            const string sql = "SELECT Id, Name FROM Categories ORDER BY Id";

            using var connection = new SqlConnection(_connectionString);
            var categories = await connection.QueryAsync<Category>(sql);
            return categories.ToList();
        }
    }
}