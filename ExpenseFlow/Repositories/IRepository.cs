namespace ExpenseFlow.Repositories
{
    // The common actions (CRUD) that every table needs.
    // T is the model class, for example Budget or Category.
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<int> AddAsync(T item);
        Task<bool> UpdateAsync(T item);
        Task<bool> DeleteAsync(int id);
    }
}
