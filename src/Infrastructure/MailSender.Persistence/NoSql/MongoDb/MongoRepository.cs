using MailSender.Application.Interfaces.DataAccess.NoSql;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Models.NoSql;
using MailSender.Persistence.NoSql.MongoDb.Extensions;
using MailSender.Persistence.NoSql.MongoDb.Models;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using ICollection = MailSender.Application.Interfaces.DataAccess.NoSql.ICollection;

namespace MailSender.Persistence.NoSql.MongoDb
{
    public class MongoRepository : INoSqlRepository
    {
        private readonly IMongoDatabase _database;
        private readonly MongoDbSettings _settings;
        private readonly IAppLogger<MongoRepository> _logger;

        public MongoRepository(IOptions<MongoDbSettings> options, IAppLogger<MongoRepository> logger)
        {
            _settings = options.Value;
            var client = new MongoClient(_settings.ConnectionURI);
            _database = client.GetDatabase(_settings.DatabaseName);
            _logger = logger;
        }

        public async Task<string> FindAndModify(string collectionName, ColumnItem filterItem, ColumnItem updateItem, CancellationToken cancellation = default)
        {
            try
            {
                var collection = GetCollection(collectionName);
                if (collection == null)
                    return String.Empty;

                var filter = GetFilterDefinition(filterItem);
                var update = GetUpdateDefinition(updateItem);
                var result = await collection.FindOneAndUpdateAsync(filter, update, cancellationToken: cancellation);
                return result?.ToJsonString()!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }

            return String.Empty;
        }
        public async Task<string> FindAndModify(string collectionName, ColumnItem filterItem, ColumnItem updateItem, OrderItem orderItem, CancellationToken cancellation = default)
        {
            try
            {
                var collection = GetCollection(collectionName);
                if (collection == null)
                    return String.Empty;

                var filter = GetFilterDefinition(filterItem);
                var update = GetUpdateDefinition(updateItem);
                var order = GetOrderDefinition(orderItem);
                var result = await collection.FindOneAndUpdateAsync(filter, update, order, cancellation);
                return result?.ToJsonString()!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }

            return String.Empty;
        }
        public async Task<T> FindAndModify<T>(string collectionName, ColumnItem filterItem, ColumnItem updateItem, CancellationToken cancellation = default) where T : ICollection
        {
            try
            {
                var collection = GetCollection<T>(collectionName);
                if (collection == null)
                    return default(T);

                var option = new FindOneAndUpdateOptions<T>()
                {
                    Projection = "{ _id : 0 }"
                };

                var filter = GetFilterDefinition<T>(filterItem);
                var update = GetUpdateDefinition<T>(updateItem);
                var result = await collection.FindOneAndUpdateAsync(filter, update, option, cancellationToken: cancellation);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }

            return default(T);
        }
        public async Task<T> FindAndModify<T>(string collectionName, List<ColumnItem> filterItems, ColumnItem updateItem, CancellationToken cancellation = default) where T : ICollection
        {
            try
            {
                var collection = GetCollection<T>(collectionName);
                if (collection == null)
                    return default(T);

                var option = new FindOneAndUpdateOptions<T>()
                {
                    Projection = "{ _id : 0 }"
                };

                var filter = GetMultipleFilterDefinition<T>(filterItems);
                var update = GetUpdateDefinition<T>(updateItem);
                var result = await collection.FindOneAndUpdateAsync(filter, update, option, cancellationToken: cancellation);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }

            return default(T);
        }
        public async Task<T> FindAndModify<T>(string collectionName, ColumnItem filterItem, List<ColumnItem> updateItems, CancellationToken cancellation = default) where T : ICollection
        {
            try
            {
                var collection = GetCollection<T>(collectionName);
                if (collection == null)
                    return default(T);

                var option = new FindOneAndUpdateOptions<T>()
                {
                    Projection = "{ _id : 0 }"
                };

                var filter = GetFilterDefinition<T>(filterItem);
                var update = GetMultipleUpdateDefinition<T>(updateItems);
                var result = await collection.FindOneAndUpdateAsync(filter, update, option, cancellationToken: cancellation);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }

            return default(T);
        }
        public async Task<T> FindAndModify<T>(string collectionName, ColumnItem filterItem, ColumnItem updateItem, OrderItem orderItem, CancellationToken cancellation = default) where T : ICollection
        {
            try
            {
                var collection = GetCollection<T>(collectionName);
                if (collection == null)
                    return default(T);

                var filter = GetFilterDefinition<T>(filterItem);
                var update = GetUpdateDefinition<T>(updateItem);
                var order = GetOrderDefinition<T>(orderItem);

                order.Projection = "{ _id : 0 }";

                var result = await collection.FindOneAndUpdateAsync(filter, update, order, cancellation);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }

            return default(T);
        }
        public async Task<T> FindAndModify<T>(string collectionName, ColumnItem filterItem, List<ColumnItem> updateItems, OrderItem orderItem, CancellationToken cancellation = default) where T : ICollection
        {
            try
            {
                var collection = GetCollection<T>(collectionName);
                if (collection == null)
                    return default(T);

                var filter = GetFilterDefinition<T>(filterItem);
                var update = GetMultipleUpdateDefinition<T>(updateItems);
                var order = GetOrderDefinition<T>(orderItem);

                order.Projection = "{ _id : 0 }";

                var result = await collection.FindOneAndUpdateAsync(filter, update, order, cancellation);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }

            return default(T);
        }
        public async Task<string> SingleAsync(string collectionName, ColumnItem filterItem, CancellationToken cancellation = default)
        {
            try
            {
                var collection = GetCollection(collectionName);
                if (collection == null)
                    return String.Empty;

                var filter = GetFilterDefinition(filterItem);
                var result = await collection.Find(filter).FirstOrDefaultAsync(cancellation);
                return result?.ToJsonString()!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }

            return String.Empty;
        }
        public async Task<T> SingleAsync<T>(string collectionName, ColumnItem filterItem, CancellationToken cancellation = default) where T : ICollection
        {
            try
            {
                var collection = GetCollection<T>(collectionName);
                if (collection == null)
                    return default(T);

                var option = new FindOptions<T>()
                {
                    Projection = "{ _id : 0}"
                };

                var filter = GetFilterDefinition<T>(filterItem);
                var result = await collection.FindSync(filter, option).FirstOrDefaultAsync(cancellation);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }

            return default(T);
        }
        public async Task<string> GetAllAsync(string collectionName, CancellationToken cancellation)
        {
            try
            {
                var collection = GetCollection(collectionName);
                if (collection == null)
                    return String.Empty;

                var result = await collection.Find(_ => true).ToListAsync(cancellation);
                return result?.ToJsonString()!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }
            return String.Empty;
        }
        public async Task<List<T>> GetAllAsync<T>(string collectionName, CancellationToken cancellation) where T : ICollection
        {
            try
            {
                var collection = GetCollection<T>(collectionName);
                if (collection == null)
                    return default(List<T>);

                var option = new FindOptions<T>()
                {
                    Projection = "{ _id : 0 }"
                };
                var result = await collection.FindSync(_ => true, option).ToListAsync(cancellation);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }
            return default(List<T>);
        }
        public async Task<List<T>> GetAsync<T>(string collectionName, ColumnItem filterItem, CancellationToken cancellation) where T : ICollection
        {
            try
            {
                var collection = GetCollection<T>(collectionName);
                if (collection == null)
                    return default(List<T>);

                var option = new FindOptions<T>()
                {
                    Projection = "{ _id : 0 }"
                };

                var filter = GetFilterDefinition<T>(filterItem);
                var result = await collection.FindSync(filter, option).ToListAsync(cancellation);
                return result;

            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task<object> AddAsync(string collectionName, object data, CancellationToken cancellation = default)
        {
            try
            {
                await CreateCollectionAsync(collectionName);

                var collection = GetCollection(collectionName);
                var doc = data.ToBsonDoc();
                var option = new InsertOneOptions()
                {

                };
                await collection.InsertOneAsync(doc, cancellationToken: cancellation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }
            return data;
        }
        public async Task<bool> AddRangeAsync(string collectionName, IEnumerable<object> dataList, CancellationToken cancellation = default)
        {
            try
            {
                await CreateCollectionAsync(collectionName);
                var collection = GetCollection(collectionName);
                var docList = dataList.ToWriteBsonDocList();
                var resıult = await collection.BulkWriteAsync(docList, cancellationToken: cancellation);
                return resıult.IsAcknowledged;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }
            return false;
        }
        public async Task<long> GetCollectionCount(string collectionName, CancellationToken cancellation = default)
        {
            try
            {
                var collection = GetCollection(collectionName);
                if (collection == null)
                    return 0;
                var count = await collection.CountDocumentsAsync(new BsonDocument(), cancellationToken: cancellation);
                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mongo db process error");
            }
            return 0;
        }

        private async Task CreateCollectionAsync(string collectionName)
        {
            bool isExist = await CollectionExistsAsync(collectionName);
            if (!isExist)
                await _database.CreateCollectionAsync(collectionName);
        }
        private IMongoCollection<BsonDocument> GetCollection(string collectionName)
        {
            return _database.GetCollection<BsonDocument>(collectionName);
        }
        private IMongoCollection<T> GetCollection<T>(string collectionName) where T : ICollection
        {
            return _database.GetCollection<T>(collectionName);
        }
        private FindOneAndUpdateOptions<BsonDocument> GetOrderDefinition(OrderItem orderItem)
        {
            var order = new FindOneAndUpdateOptions<BsonDocument>();
            if (orderItem.OrderType == Application.Models.Common.Constants.OrderType.ASC)
                order.Sort = Builders<BsonDocument>.Sort.Ascending(orderItem.ColumnName);
            else if (orderItem.OrderType == Application.Models.Common.Constants.OrderType.DESC)
                order.Sort = Builders<BsonDocument>.Sort.Descending(orderItem.ColumnName);
            return order;
        }
        private FindOneAndUpdateOptions<T> GetOrderDefinition<T>(OrderItem orderItem)
        {
            var order = new FindOneAndUpdateOptions<T>();
            if (orderItem.OrderType == Application.Models.Common.Constants.OrderType.ASC)
                order.Sort = Builders<T>.Sort.Ascending(orderItem.ColumnName);
            else if (orderItem.OrderType == Application.Models.Common.Constants.OrderType.DESC)
                order.Sort = Builders<T>.Sort.Descending(orderItem.ColumnName);
            return order;
        }
        private UpdateDefinition<BsonDocument> GetUpdateDefinition(ColumnItem updateItem)
        {
            return Builders<BsonDocument>.Update.Set(updateItem.Name, updateItem.Value);
        }
        private UpdateDefinition<T> GetUpdateDefinition<T>(ColumnItem updateItem)
        {
            var builder = Builders<T>.Update;
            return builder.Set(updateItem.Name, updateItem.Value);
        }
        private UpdateDefinition<T> GetMultipleUpdateDefinition<T>(List<ColumnItem> updateItems)
        {
            var builder = Builders<T>.Update;

            UpdateDefinition<T> def = null;
            foreach (var updateItem in updateItems)
            {
                if (def == null)
                {
                    def = builder.Set(updateItem.Name, updateItem.Value);
                    continue;
                }
                def = def.Set(updateItem.Name, updateItem.Value);
            }
            return def;
        }
        private FilterDefinition<BsonDocument> GetFilterDefinition(ColumnItem filterItem)
        {
            var builder = Builders<BsonDocument>.Filter;
            var filter = builder.Eq(filterItem.Name, filterItem.Value);
            return filter;
        }
        private FilterDefinition<T> GetFilterDefinition<T>(ColumnItem filterItem) where T : ICollection
        {
            var builder = Builders<T>.Filter;
            var filter = builder.Eq(filterItem.Name, filterItem.Value);
            return filter;
        }
        private FilterDefinition<T> GetMultipleFilterDefinition<T>(List<ColumnItem> filterItems) where T : ICollection
        {
            var builder = Builders<T>.Filter;

            FilterDefinition<T> def = null;
            foreach (var filterItem in filterItems)
            {
                if(def == null)
                {
                    def = builder.Eq(filterItem.Name, filterItem.Value);
                    continue;
                }

                def &= builder.Eq(filterItem.Name, filterItem.Value);
            }

            return def;
        }
        private async Task<bool> CollectionExistsAsync(string collectionName)
        {
            var filter = new BsonDocument("name", collectionName);
            var collections = await _database.ListCollectionsAsync(new ListCollectionsOptions { Filter = filter });
            return await collections.AnyAsync();
        }
    }
}