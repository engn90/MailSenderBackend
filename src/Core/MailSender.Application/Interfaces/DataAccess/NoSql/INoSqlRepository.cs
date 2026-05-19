using MailSender.Application.Models.NoSql;

namespace MailSender.Application.Interfaces.DataAccess.NoSql
{
    public interface INoSqlRepository
    {
        Task<string> FindAndModify(string collectionName, ColumnItem filterItem, ColumnItem updateItem, CancellationToken cancellation = default);
        Task<string> FindAndModify(string collectionName, ColumnItem filterItem, ColumnItem updateItem, OrderItem orderItem, CancellationToken cancellation = default);
        Task<T> FindAndModify<T>(string collectionName, ColumnItem filterItem, ColumnItem updateItem, CancellationToken cancellation = default) where T : ICollection;
        Task<T> FindAndModify<T>(string collectionName, ColumnItem filterItem, List<ColumnItem> updateItems, CancellationToken cancellation = default) where T : ICollection;
        Task<T> FindAndModify<T>(string collectionName, ColumnItem filterItem, ColumnItem updateItem, OrderItem orderItem, CancellationToken cancellation = default) where T : ICollection;
        Task<T> FindAndModify<T>(string collectionName, ColumnItem filterItem, List<ColumnItem> updateItems, OrderItem orderItem, CancellationToken cancellation = default) where T : ICollection;
        Task<T> FindAndModify<T>(string collectionName, List<ColumnItem> filterItems, ColumnItem updateItem, CancellationToken cancellation = default) where T : ICollection;
        Task<string> SingleAsync(string collectionName, ColumnItem filterItem, CancellationToken cancellation=default);
        Task<T> SingleAsync<T>(string collectionName, ColumnItem filterItem, CancellationToken cancellation = default) where T : ICollection;
        Task<string> GetAllAsync(string collectionName, CancellationToken cancellation = default);
        Task<List<T>> GetAllAsync<T>(string collectionName, CancellationToken cancellation) where T : ICollection;
        Task<List<T>> GetAsync<T>(string collectionName, ColumnItem filterItem, CancellationToken cancellation) where T : ICollection;
        Task<object> AddAsync(string collectionName, object data, CancellationToken cancellation = default);
        Task<bool> AddRangeAsync(string collectionName, IEnumerable<object> dataList, CancellationToken cancellation = default);
        Task<long> GetCollectionCount(string collectionName, CancellationToken cancellation = default);
    }
}
