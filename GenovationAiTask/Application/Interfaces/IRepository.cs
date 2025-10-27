using System.Linq.Expressions;

namespace GenovationAiTask.Application.Interfaces;

public interface IRepository<T> : IReadRepository<T> where T : class
{
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}

