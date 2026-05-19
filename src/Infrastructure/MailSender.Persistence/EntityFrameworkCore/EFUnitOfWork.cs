using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.DataAccess.Contexts;
using MailSender.Domain.Common;
using MailSender.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace MailSender.Persistence.EntityFrameworkCore
{
    public class EFUnitOfWork<TContext> : IUnitOfWork, IDisposable where TContext : DbContext
    {
        private readonly TContext _context;
        private IDbContextTransaction _dbContextTransaction;
        private Dictionary<Type, object> _repositories;
        public EFUnitOfWork(TContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IRepositoryAsync<T> GetRepositoryAsync<T>() where T : BaseEntity
        {
            if (_repositories == null) _repositories = new Dictionary<Type, object>();

            var type = typeof(T);
            if (!_repositories.ContainsKey(type)) _repositories[type] = new EFRepositoryAsync<T>(_context);
            return (IRepositoryAsync<T>)_repositories[type];
        }

        public async Task StartTransaction(CancellationToken cancellationToken = default)
        {
            _dbContextTransaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }
        public async Task CloseTransaction(CancellationToken cancellationToken = default)
        {
            await _dbContextTransaction?.CommitAsync(cancellationToken);
            _dbContextTransaction?.Dispose();
        }
        public async Task RollbackTransaction(CancellationToken cancellationToken = default)
        {
            await _dbContextTransaction?.RollbackAsync(cancellationToken);
            _dbContextTransaction?.Dispose();
        }


        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        public void Dispose()
        {
            _context?.Dispose();
            _dbContextTransaction?.Dispose();
        }
    }

    public class EFUnitOfWork<TContext, TContextType> : EFUnitOfWork<TContext>, IUnitOfWork<TContextType> where TContext : DbContext where TContextType : IDbContext
    {
        public EFUnitOfWork(TContext context) : base(context)
        {

        }
    }
}
