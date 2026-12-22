using Dapper;
using ExpenseFlow.Models;
using Microsoft.Data.SqlClient;

namespace ExpenseFlow.Repositories
{
    // Runs the SQL for expense claims using Dapper.
    public class ExpenseClaimRepository : IExpenseClaimRepository
    {
        private readonly string _connectionString;

        // ASP.NET Core passes in the settings from appsettings.json
        public ExpenseClaimRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        // One member's claims, newest first
        public async Task<List<ExpenseClaim>> GetByUserAsync(string userId)
        {
            const string sql = @"SELECT * FROM ExpenseClaims
                                 WHERE UserId = @UserId
                                 ORDER BY Id DESC";

            using var connection = new SqlConnection(_connectionString);
            var claims = await connection.QueryAsync<ExpenseClaim>(sql, new { UserId = userId });
            return claims.ToList();
        }

        // Claims waiting for review, with the name of the member who submitted each one
        public async Task<List<ExpenseClaim>> GetPendingAsync()
        {
            const string sql = @"SELECT c.*, u.Id, u.FullName
                                 FROM ExpenseClaims c
                                 INNER JOIN AspNetUsers u ON u.Id = c.UserId
                                 WHERE c.Status = @Status
                                 ORDER BY c.Id DESC";

            using var connection = new SqlConnection(_connectionString);

            // Each row holds a claim AND a user. Dapper starts the user
            // at the second "Id" column (splitOn), then we join the two objects.
            var claims = await connection.QueryAsync<ExpenseClaim, ApplicationUser, ExpenseClaim>(
                sql,
                (claim, user) =>
                {
                    claim.User = user;
                    return claim;
                },
                new { Status = ClaimStatus.Pending },
                splitOn: "Id");

            return claims.ToList();
        }

        // One claim, or null if it does not exist
        public async Task<ExpenseClaim?> GetByIdAsync(int id)
        {
            const string sql = "SELECT * FROM ExpenseClaims WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ExpenseClaim>(sql, new { Id = id });
        }

        // Sum of all approved claims (0 if there are none)
        public async Task<decimal> GetApprovedTotalAsync()
        {
            const string sql = @"SELECT ISNULL(SUM(Amount), 0)
                                 FROM ExpenseClaims
                                 WHERE Status = @Status";

            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<decimal>(sql, new { Status = ClaimStatus.Approved });
        }

        // Saves a new claim and returns the Id the database gave it
        public async Task<int> AddAsync(ExpenseClaim claim)
        {
            const string sql = @"INSERT INTO ExpenseClaims
                                     (Title, Category, Amount, ExpenseDate, Description,
                                      Status, ReviewNote, SubmittedAt, UserId)
                                 OUTPUT INSERTED.Id
                                 VALUES
                                     (@Title, @Category, @Amount, @ExpenseDate, @Description,
                                      @Status, @ReviewNote, @SubmittedAt, @UserId)";

            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<int>(sql, claim);
        }

        // Approves or rejects a claim. Only a Pending claim can be reviewed,
        // so this returns false if it was already reviewed or does not exist.
        public async Task<bool> ReviewAsync(int id, ClaimStatus status, string? reviewNote)
        {
            const string sql = @"UPDATE ExpenseClaims
                                 SET Status = @Status, ReviewNote = @ReviewNote
                                 WHERE Id = @Id AND Status = @Pending";

            using var connection = new SqlConnection(_connectionString);
            int rows = await connection.ExecuteAsync(sql, new
            {
                Id = id,
                Status = status,
                ReviewNote = reviewNote,
                Pending = ClaimStatus.Pending
            });
            return rows == 1;
        }
    }
}