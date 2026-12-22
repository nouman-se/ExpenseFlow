using Dapper;
using Microsoft.Data.SqlClient;

namespace ExpenseFlow.Repositories
{
    // The common CRUD code, written once for every table, using Dapper.
    // It is abstract: we never create it directly, other repositories inherit it.
    // "virtual" methods can be changed (overridden) by a child, as CategoryRepository does.
    public abstract class Repository<T> : IRepository<T> where T : class
    {
        private readonly string _connectionString;
        private readonly string _tableName;
        private readonly List<string> _columns;

        protected Repository(IConfiguration configuration, string tableName)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            _tableName = tableName;

            // Read the column names from the properties of T (this is called reflection).
            // Skipped: Id (the database numbers it), calculated properties (no setter),
            // and other objects such as ExpenseClaim.User (they are not columns).
            _columns = typeof(T).GetProperties()
                .Where(p => p.Name != "Id"
                         && p.CanWrite
                         && (p.PropertyType.IsValueType || p.PropertyType == typeof(string)))
                .Select(p => p.Name)
                .ToList();
        }

        // The child repositories use this for their own special queries
        protected SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // READ: all rows
        public virtual async Task<List<T>> GetAllAsync()
        {
            string sql = $"SELECT * FROM {_tableName} ORDER BY Id";

            using var connection = CreateConnection();
            var items = await connection.QueryAsync<T>(sql);
            return items.ToList();
        }

        // READ: one row, or null if it does not exist
        public async Task<T?> GetByIdAsync(int id)
        {
            string sql = $"SELECT * FROM {_tableName} WHERE Id = @Id";

            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<T>(sql, new { Id = id });
        }

        // CREATE: saves a new row and returns the Id the database gave it
        public virtual async Task<int> AddAsync(T item)
        {
            // For Budget this gives: Name, TotalAmount  and  @Name, @TotalAmount
            string columns = string.Join(", ", _columns);
            string values = string.Join(", ", _columns.Select(c => "@" + c));

            string sql = $"INSERT INTO {_tableName} ({columns}) OUTPUT INSERTED.Id VALUES ({values})";

            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sql, item);
        }

        // UPDATE: saves every column of the row. Returns false if it does not exist.
        public virtual async Task<bool> UpdateAsync(T item)
        {
            // For Budget this gives: Name = @Name, TotalAmount = @TotalAmount
            string changes = string.Join(", ", _columns.Select(c => $"{c} = @{c}"));

            string sql = $"UPDATE {_tableName} SET {changes} WHERE Id = @Id";

            using var connection = CreateConnection();
            int rows = await connection.ExecuteAsync(sql, item);
            return rows == 1;
        }

        // DELETE: removes one row. Returns false if it does not exist.
        public virtual async Task<bool> DeleteAsync(int id)
        {
            string sql = $"DELETE FROM {_tableName} WHERE Id = @Id";

            using var connection = CreateConnection();
            int rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows == 1;
        }
    }
}
