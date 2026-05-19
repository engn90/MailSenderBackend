using MailSender.Domain.Common;
using System.Linq.Expressions;

namespace MailSender.Application.Interfaces.DataAccess
{
    public interface IRepositoryAsync<T> where T : BaseEntity
    {
        IQueryable<T> Table { get; }
        IQueryable<T> TableNoTracking { get; }
        Task<T> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<T> SingleAsync(Expression<Func<T, bool>> predicate = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, bool disableTracking = true, CancellationToken cancellationToken = default);
        Task<T> SingleAsync(Expression<Func<T, bool>> predicate = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, bool disableTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes);

        Task<IList<T>> GetAllAsync(Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default);
        Task<IList<T>> GetAllAsync(Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes);
        Task<List<TResult>> GetAllAsync<TResult>(Expression<Func<T, TResult>> selector, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true ,CancellationToken cancellationToken = default);
        Task<List<TResult>> GetAllAsync<TResult>(Expression<Func<T, TResult>> selector, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes);

        Task<IList<T>> GetListAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default);
        Task<IList<T>> GetListAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes);
        Task<IList<TResult>> GetListAsync<TResult>(Expression<Func<T, TResult>> selector, Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default);
        Task<IList<TResult>> GetListAsync<TResult>(Expression<Func<T, TResult>> selector, Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, int take = 0, bool disableTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes);

        Task<int> CountTotalAsync(CancellationToken cancellationToken = default);

        Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
        Task AddAsync(CancellationToken cancellationToken = default,params T[] entities);
        Task AddAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

        Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(CancellationToken cancellationToken = default,params T[] entities);
        Task UpdateAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

        Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(object id, CancellationToken cancellationToken = default);
        Task DeleteAsync(CancellationToken cancellationToken = default,params T[] entities);
        Task DeleteAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

        Task<List<TResult>> ExecuteQueryAsync<TResult>(IQueryable<TResult> query, CancellationToken cancellationToken = default);
    }
}
