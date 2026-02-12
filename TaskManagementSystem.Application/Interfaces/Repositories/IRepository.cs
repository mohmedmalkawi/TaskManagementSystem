using System.Collections.Generic;
using System.Linq.Expressions;

namespace TaskManagmentSystem.Application.Interfaces.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
       
        Task<TResult?> GetAsync<TResult>(Expression<Func<T, bool>> predicate, Expression<Func<T, TResult>> selector);

        Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>> predicate);
        
        Task<IReadOnlyList<TResult>> ListAsync<TResult>(Expression<Func<T, bool>> predicate, Expression<Func<T, TResult>> selector);

        Task<(IReadOnlyList<TResult> Data, int TotalCount)> GetPageAsync<TResult>(
            Func<IQueryable<T>, IQueryable<TResult>> queryTransformer,
            int pageIndex = 0,
            int pageSize = 10);

        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        
        Task<int> AddAsync(T entity);
    }
}
