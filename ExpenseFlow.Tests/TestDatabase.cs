using ExpenseFlow.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseFlow.Tests
{
    // Creates a separate, empty database for the tests and deletes it at the end.
    // The real ExpenseFlow database is never touched.
    public class TestDatabase : IDisposable
    {
        public const string ConnectionString =
            "Server=(localdb)\\mssqllocaldb;Database=ExpenseFlowTests;Trusted_Connection=True";

        // xUnit runs this once, before the first test
        public TestDatabase()
        {
            using var context = CreateContext();
            context.Database.EnsureDeleted();   // left over if an earlier run was stopped
            context.Database.EnsureCreated();   // makes the tables and starting categories from our model classes
        }

        // xUnit runs this once, after the last test
        public void Dispose()
        {
            using var context = CreateContext();
            context.Database.EnsureDeleted();
        }

        public ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(ConnectionString)
                .Options;
            return new ApplicationDbContext(options);
        }
    }
}
