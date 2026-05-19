using MailSender.Application.Interfaces.DataAccess.Contexts;
using MailSender.Domain.Common;

namespace MailSender.Application.Interfaces.DataAccess
{
    public interface IUnitOfWork : IDisposable
    {
        IRepositoryAsync<T> GetRepositoryAsync<T>() where T : BaseEntity;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task StartTransaction(CancellationToken cancellationToken = default);
        Task CloseTransaction(CancellationToken cancellationToken = default);
        Task RollbackTransaction(CancellationToken cancellationToken = default);
    }

    public interface IUnitOfWork<TContext> : IUnitOfWork where TContext : IDbContext
    {
    }
}
