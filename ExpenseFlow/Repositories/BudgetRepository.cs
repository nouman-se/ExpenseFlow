using Dapper;
using ExpenseFlow.Models;

namespace ExpenseFlow.Repositories
{
    // The common CRUD comes from Repository<Budget>.
    public class BudgetRepository : Repository<Budget>, IBudgetRepository
    {
        public BudgetRepository(IConfiguration configuration)
            : base(configuration, "Budgets")
        {
        }

        // The organization's budget (one row), or null if there is none
        public async Task<Budget?> GetAsync()
        {
            const string sql = "SELECT TOP 1 * FROM Budgets ORDER BY Id";

            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Budget>(sql);
        }
    }
}
