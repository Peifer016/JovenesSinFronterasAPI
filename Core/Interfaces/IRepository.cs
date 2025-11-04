using System.Linq.Expressions;

namespace Core.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<IEnumerable<T>> GetAsync();
        Task<T?> GetAsync(int id);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<int> AddAsync(T entity);
        Task UpdateAsync();
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}