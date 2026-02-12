using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskManagementSystem.Infrastructure.Persistence.Context;
using TaskManagmentSystem.Application.Interfaces.Repositories;
using TaskManagmentSystem.Domain.Entities.Base;

namespace TaskManagementSystem.Infrastructure.Persistence.Repositories
{
    public class EfRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly DbSet<T> _dbSet;

        public EfRepository(TaskManagmentDbContext context)
        {
            _dbSet = context.Set<T>();
        }

        public Task<T?> GetAsync(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);
        }

        public Task<TResult?> GetAsync<TResult>(
            Expression<Func<T, bool>> predicate,
            Expression<Func<T, TResult>> selector)
        {
            return _dbSet.AsNoTracking()
                         .Where(predicate)
                         .Select(selector)
                         .FirstOrDefaultAsync();
        }

        public async Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AsNoTracking()
                               .Where(predicate)
                               .ToListAsync();
        }

        public async Task<IReadOnlyList<TResult>> ListAsync<TResult>(
            Expression<Func<T, bool>> predicate,
            Expression<Func<T, TResult>> selector)
        {
            return await _dbSet.AsNoTracking()
                               .Where(predicate)
                               .Select(selector)
                               .ToListAsync();
        }

        public async Task<(IReadOnlyList<TResult> Data, int TotalCount)> GetPageAsync<TResult>(
            Func<IQueryable<T>, IQueryable<TResult>> queryTransformer,
            int pageIndex = 0,
            int pageSize = 10)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            var transformedQuery = queryTransformer(query);

            int totalCount = await transformedQuery.CountAsync();

            var data = await transformedQuery
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }

        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.AnyAsync(predicate);
        }

        public async Task<int> AddAsync(T entity)
        {
          var result =  _dbSet.Add(entity); // I use Add not AddAsync because AddAsync is not thread-safe
                                // so Parallel Add calls on the same DbContext break the Unit of Work.
                                // since the Ids generated in SaveChages so no need to use AddAsync and take the risk of misusing it.

            await Task.CompletedTask; // async-friendly API

            return result.Entity.Id;
        }
    }
}