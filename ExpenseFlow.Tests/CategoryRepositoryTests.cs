using ExpenseFlow.Models;
using ExpenseFlow.Repositories;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace ExpenseFlow.Tests
{
    // Tests the CRUD methods of CategoryRepository.
    // Every test has three parts: Arrange (prepare), Act (call the method), Assert (check the result).
    // Every test adds its own category, so the tests do not depend on each other.
    public class CategoryRepositoryTests : IClassFixture<TestDatabase>
    {
        private readonly TestDatabase _database;
        private readonly CategoryRepository _repository;

        // xUnit runs this before every test, so each test gets a new repository with an empty cache
        public CategoryRepositoryTests(TestDatabase database)
        {
            _database = database;

            // The repository asks for its connection string by name, as in appsettings.json
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = TestDatabase.ConnectionString
                })
                .Build();

            _repository = new CategoryRepository(
                configuration,
                new MemoryCache(new MemoryCacheOptions()),
                NullLogger<CategoryRepository>.Instance);   // a logger that writes nothing
        }

        // CREATE
        [Fact]
        public async Task AddAsync_SavesTheCategory()
        {
            // Arrange
            var category = new Category { Name = "Fuel" };

            // Act
            int id = await _repository.AddAsync(category);

            // Assert
            var saved = await _repository.GetByIdAsync(id);
            Assert.NotNull(saved);
            Assert.Equal("Fuel", saved.Name);
        }

        // READ
        [Fact]
        public async Task GetAllAsync_IncludesACategoryAddedLater()
        {
            // Arrange: the first call puts the list in the cache
            var before = await _repository.GetAllAsync();
            int id = await _repository.AddAsync(new Category { Name = "Rent" });

            // Act
            var after = await _repository.GetAllAsync();

            // Assert: the new category is there, so the old cached list was not used
            Assert.Equal(before.Count + 1, after.Count);
            Assert.Contains(after, c => c.Id == id && c.Name == "Rent");
        }

        // UPDATE
        [Fact]
        public async Task UpdateAsync_ChangesTheName()
        {
            // Arrange
            int id = await _repository.AddAsync(new Category { Name = "Books" });

            // Act
            bool updated = await _repository.UpdateAsync(new Category { Id = id, Name = "Library" });

            // Assert
            var saved = await _repository.GetByIdAsync(id);
            Assert.True(updated);
            Assert.NotNull(saved);
            Assert.Equal("Library", saved.Name);
        }

        // DELETE
        [Fact]
        public async Task DeleteAsync_RemovesAnUnusedCategory()
        {
            // Arrange
            int id = await _repository.AddAsync(new Category { Name = "Decoration" });

            // Act
            bool deleted = await _repository.DeleteAsync(id);

            // Assert
            Assert.True(deleted);
            Assert.Null(await _repository.GetByIdAsync(id));
        }

        // DELETE, our own rule: a category that a claim uses must stay
        [Fact]
        public async Task DeleteAsync_KeepsACategoryUsedByAClaim()
        {
            // Arrange: a category, and a member with one claim in it
            int id = await _repository.AddAsync(new Category { Name = "Sports" });

            using var context = _database.CreateContext();
            var member = new ApplicationUser { UserName = "test@expenseflow.com", FullName = "Test Member" };
            context.Users.Add(member);
            context.ExpenseClaims.Add(new ExpenseClaim
            {
                Title = "Football",
                Category = "Sports",
                Amount = 1500,
                ExpenseDate = DateTime.Today,
                UserId = member.Id
            });
            await context.SaveChangesAsync();

            // Act
            bool deleted = await _repository.DeleteAsync(id);

            // Assert
            Assert.False(deleted);
            Assert.NotNull(await _repository.GetByIdAsync(id));
        }
    }
}
