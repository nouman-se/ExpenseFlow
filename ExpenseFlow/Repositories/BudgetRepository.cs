using Dapper;
using ExpenseFlow.Models;
using Microsoft.Data.SqlClient;

namespace ExpenseFlow.Repositories
{
    // Runs the SQL for the budget using Dapper.
    public class BudgetRepository : IBudgetRepository
    {
        private readonly string _connectionString;

        public BudgetRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        // The organization's budget (one row), or null if there is none
        public async Task<Budget?> GetAsync()
        {
            const string sql = "SELECT TOP 1 * FROM Budgets ORDER BY Id";

            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Budget>(sql);
        }

        // Saves a new name and total. Returns false if the budget does not exist.
        public async Task<bool> UpdateAsync(Budget budget)
        {
            const string sql = @"UPDATE Budgets
                                 SET Name = @Name, TotalAmount = @TotalAmount
                                 WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            int rows = await connection.ExecuteAsync(sql, budget);
            return rows == 1;
        }
    }
}