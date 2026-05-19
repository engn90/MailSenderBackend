using MailSender.Application.Interfaces.DataAccess;
using MailSender.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace MailSender.Persistence.EntityFrameworkCore.Repositories
{
    public class EFRepositoryAsync<T> : IRepositoryAsync<T> where T : BaseEntity
    {
        private readonly DbContext _dbContext;
        private readonly DbSet<T> _dbSet;
        public EFRepositoryAsync(DbContext context)
        {
            _dbContext = context;
            _dbSet = _dbContext.Set<T>();
        }
        public virtual IQueryable<T> Table => _dbSet;
        public virtual IQueryable<T> TableNoTracking => _dbSet.AsNoTracking();
        public async Task<T> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(id, cancellationToken);
        }
        public async Task<T> SingleAsync(Expression<Func<T, bool>> predicate = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, bool disableTracking = true, CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet;
            if (disableTracking) query = query.AsNoTracking();

            if (predicate != null) query = query.Where(predicate);

            if (orderBy != null)
                return await orderBy(query).FirstOrDefaultAsync(cancellationToken);

            return await query.FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<T> SingleAsync(Expression<Func<T, bool>> predicate = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, bool disableTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (disableTracking) query = query.AsNoTracking();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (predicate != null) query = query.Where(predicate);

            if (orderBy != null)
                return await orderBy(query).FirstOrDefaultAsync(cancellationToken);

            return await query.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IList<T>> GetAllAsync(Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet;
            if (disableTracking) query = query.AsNoTracking();

            if (take != 0) query = query.Take(take);

            if (orderBy != null)
                query = orderBy(query);

            return await query.ToListAsync(cancellationToken);
        }
        public async Task<IList<T>> GetAllAsync(Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (disableTracking) query = query.AsNoTracking();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                   query = query.Include(include);
                }
            }

            if (take != 0) query = query.Take(take);

            if (orderBy != null)
                query = orderBy(query);

            return await query.ToListAsync(cancellationToken);
        }
        public async Task<List<TResult>> GetAllAsync<TResult>(Expression<Func<T, TResult>> selector, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet;
            if (disableTracking) query = query.AsNoTracking();

            if (take != 0) query = query.Take(take);

            if (orderBy != null)
                query = orderBy(query);

            return await query.Select(selector).ToListAsync(cancellationToken);
        }
        public async Task<List<TResult>> GetAllAsync<TResult>(Expression<Func<T, TResult>> selector, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (disableTracking) query = query.AsNoTracking();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                   query = query.Include(include);
                }
            }

            if (take != 0) query = query.Take(take);

            if (orderBy != null)
                query = orderBy(query);

            return await query.Select(selector).ToListAsync(cancellationToken);
        }

        public async Task<IList<TResult>> ExecuteQueryAsync<TResult>(IQueryable<TResult> query)
        {
            return await query.ToListAsync();
        }

        public async Task<IList<T>> GetListAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet;
            if (disableTracking) query = query.AsNoTracking();

            if (predicate != null) query = query.Where(predicate);

            if (take != 0) query = query.Take(take);

            if (orderBy != null)
                query = orderBy(query);

            return await query.ToListAsync(cancellationToken);
        }
        public async Task<IList<T>> GetListAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (disableTracking) query = query.AsNoTracking();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (predicate != null) query = query.Where(predicate);

            if (take != 0) query = query.Take(take);

            if (orderBy != null)
                query = orderBy(query);

            return await query.ToListAsync(cancellationToken);
        }
        public async Task<IList<TResult>> GetListAsync<TResult>(Expression<Func<T, TResult>> selector, Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet;
            if (disableTracking) query = query.AsNoTracking();

            if (predicate != null) query = query.Where(predicate);

            if (take != 0) query = query.Take(take);

            if (orderBy != null)
                query = orderBy(query);

            return await query.Select(selector).ToListAsync(cancellationToken);
        }
        public async Task<IList<TResult>> GetListAsync<TResult>(Expression<Func<T, TResult>> selector, Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (disableTracking) query = query.AsNoTracking();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (predicate != null) query = query.Where(predicate);

            if (take != 0) query = query.Take(take);

            if (orderBy != null)
                query = orderBy(query);

            return await query.Select(selector).ToListAsync(cancellationToken);
        }

        public async Task<int> CountTotalAsync(CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet;
            query = query.AsNoTracking();

            return await query.CountAsync(cancellationToken);
        }

        public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
            return entity;
        }
        public async Task AddAsync(CancellationToken cancellationToken = default, params T[] entities)
        {
            await _dbSet.AddRangeAsync(entities, cancellationToken);
        }
        public async Task AddAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddRangeAsync(entities, cancellationToken);
        }

        public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Update(entity);
            await Task.CompletedTask;
        }
        public async Task UpdateAsync(CancellationToken cancellationToken = default, params T[] entities)
        {
            _dbSet.UpdateRange(entities);
            await Task.CompletedTask;
        }
        public async Task UpdateAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            _dbSet.UpdateRange(entities);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Remove(entity);
            await Task.CompletedTask;
        }
        public async Task DeleteAsync(object id, CancellationToken cancellationToken = default)
        {
            var typeInfo = typeof(T).GetTypeInfo();
            var key = _dbContext.Model.FindEntityType(typeInfo).FindPrimaryKey().Properties.FirstOrDefault();
            var property = typeInfo.GetProperty(key?.Name);
            if (property != null)
            {
                var entity = Activator.CreateInstance<T>();
                property.SetValue(entity, id);
                _dbSet.Attach(entity);
                _dbSet.Remove(entity);
            }
            else
            {
                var entity = await _dbSet.FindAsync(id, cancellationToken);
                if (entity != null) await DeleteAsync(entity, cancellationToken);
            }
        }
        public async Task DeleteAsync(CancellationToken cancellationToken = default, params T[] entities)
        {
            _dbSet.RemoveRange(entities);
            await Task<T>.CompletedTask;
        }
        public async Task DeleteAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            _dbSet.RemoveRange(entities);
            await Task<T>.CompletedTask;
        }

        public async Task<List<TResult>> ExecuteQueryAsync<TResult>(IQueryable<TResult> query, CancellationToken cancellationToken = default)
        {
            return await query.ToListAsync(cancellationToken);
        }
        public void Dispose()
        {
            _dbContext?.Dispose();
        }
    }
}
