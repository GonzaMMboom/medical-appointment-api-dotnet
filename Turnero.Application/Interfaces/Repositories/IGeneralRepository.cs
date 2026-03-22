using System.Linq.Expressions;

namespace Turnero.Application.Interfaces.Repositories;

public interface IGeneralRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);

    void Update(T entity);

    void Delete(T entity);
}
