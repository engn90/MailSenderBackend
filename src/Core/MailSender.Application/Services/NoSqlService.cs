using MailSender.Application.Hubs;
using MailSender.Application.Interfaces.DataAccess.NoSql;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MailSender.Application.Models.NoSql;
using MailSender.Application.Models.NoSql.Collections;
using Microsoft.AspNetCore.SignalR;
using System.Data;
using static MailSender.Domain.Constants;

namespace MailSender.Application.Services
{
    public class NoSqlService : INoSqlService
    {
        private readonly INoSqlRepository _noSqlRepository;
        private readonly IHubContext<MessageSendHub, IMessageSendHub> _hubContext;
        public NoSqlService(INoSqlRepository noSqlRepository, IHubContext<MessageSendHub, IMessageSendHub> hubContext)
        {
            _noSqlRepository = noSqlRepository;
            _hubContext = hubContext;
        }

        public async Task<ApplicationResult<Empty>> AddMessageSendCollectionAsync(MessageSendCollection collection, CancellationToken cancellationToken)
        {
            string collectionName = nameof(MessageSendCollection);
            var result = await _noSqlRepository.AddAsync(collectionName, collection, cancellationToken);
            if (result == null)
                return ApplicationResult<Empty>.Fail("The operation to save MessageSendCollection to the no sql has resulted failure.");

            return ApplicationResult<Empty>.Success();
        }
        public async Task<ApplicationResult<Empty>> AddMessageSendDetailListAsync(List<MessageSendDetailCollection> collectionList, CancellationToken cancellationToken)
        {
            if (collectionList == null || collectionList.Count == 0)
                return ApplicationResult<Empty>.Fail($"Could not be found {nameof(MessageSendDetailCollection)} list");

            int messageSendId = collectionList.First().MessageSendId;

            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var result = await _noSqlRepository.AddRangeAsync(collectionName, collectionList, cancellationToken);
            if (result == false)
                return ApplicationResult<Empty>.Fail("The operation to save MessageSendDetailCollection List to the no sql has resulted failure.");

            return ApplicationResult<Empty>.Success();
        }
        public async Task<bool> CheckMessageSend(int messageSendId, string statusSystemName, CancellationToken cancellation)
        {
            var getMessageSendResult = await GetMessageSendCollectionAsync(messageSendId, cancellation);
            if (!getMessageSendResult.Succeeded)
                return false;

            var messageSendCollection = getMessageSendResult.Data;
            if (messageSendCollection.StatusName == statusSystemName)
                return true;

            return false;
        }
        public async Task<bool> IsCompletedMessageSendCollectionAsync(int messageSendId, CancellationToken cancellationToken)
        {
            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var result = await _noSqlRepository.GetAllAsync<MessageSendDetailCollection>(collectionName, cancellationToken);
            if (result == null || result.Count() == 0)
                return false;

            var collectionStatusList = result.Select(x => x.StatusSystemName);

            List<string> notCompletedStatus = new List<string>() {
                MessageSendDetailStatusSystemName.Initial,
                MessageSendDetailStatusSystemName.Generated,
                MessageSendDetailStatusSystemName.Sending,
                MessageSendDetailStatusSystemName.Paused
            };

            var notCompletedList = collectionStatusList.Where(x => notCompletedStatus.Contains(x));
            return !(notCompletedList != null && notCompletedList.Count() > 0);
        }
        public async Task<ApplicationResult<MessageSendCollection>> GetMessageSendCollectionAsync(int messageSendId, CancellationToken cancellationToken)
        {
            string collectionName = nameof(MessageSendCollection);
            var filter = new ColumnItem("MessageSendId", messageSendId);
            var collection = await _noSqlRepository.SingleAsync<MessageSendCollection>(collectionName, filter, cancellationToken);
            if (collection == null)
                return ApplicationResult<MessageSendCollection>.Fail($"Could not be found data in no sql.Message Send Id : {messageSendId}");

            return ApplicationResult<MessageSendCollection>.Success(collection);
        }

        public async Task<ApplicationResult<List<MessageSendDetailCollection>>> GetAllMessageSendDetailCollectionAsync(int messageSendId, CancellationToken cancellationToken)
        {
            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var result = await _noSqlRepository.GetAllAsync<MessageSendDetailCollection>(collectionName, cancellationToken);
            if (result == null || result.Count() == 0)
                return ApplicationResult<List<MessageSendDetailCollection>>.Fail($"There is no data in no sql.Collection Name : {collectionName}");

            return ApplicationResult<List<MessageSendDetailCollection>>.Success(result);
        }
        public async Task<ApplicationResult<MessageSendDetailCollection>> GetMessageSendDetailCollection(int messageSendId, int messageSendDetailId, CancellationToken cancellationToken)
        {
            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var filter = new ColumnItem("MessageSendDetailId", messageSendDetailId);

            var data = await _noSqlRepository.SingleAsync<MessageSendDetailCollection>(collectionName, filter, cancellationToken);
            if (data == null)
                return ApplicationResult<MessageSendDetailCollection>.Fail($"Could not ben found {nameof(MessageSendDetailCollection)}. messageSendDetailId : {messageSendDetailId}");

            return ApplicationResult<MessageSendDetailCollection>.Success(data);
        }
        public async Task<ApplicationResult<List<MessageSendDetailCollection>>> GetMessageSendDetailCollectionByStatus(int messageSendId, string statusName, CancellationToken cancellationToken)
        {
            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var filter = new ColumnItem("StatusSystemName", statusName);

            var list = await _noSqlRepository.GetAsync<MessageSendDetailCollection>(collectionName, filter, cancellationToken);
            if (list == null)
                return ApplicationResult<List<MessageSendDetailCollection>>.Fail($"Could not ben found {nameof(MessageSendDetailCollection)} for status {statusName}");

            return ApplicationResult<List<MessageSendDetailCollection>>.Success(list);
        }
    
        public async Task UpdateMessageSendCollectionStaus(int messageSendId, string statusName, CancellationToken cancellationToken, DateTime? date = null)
        {
            string collectionName = nameof(MessageSendCollection);
            var filter = new ColumnItem("MessageSendId", messageSendId);

            List<ColumnItem> updadetes = new List<ColumnItem>();
            updadetes.Add(new ColumnItem("StatusName", statusName));
            if (statusName == MessageSendStatusSystemName.Completed && date.HasValue)
                updadetes.Add(new ColumnItem("EndData", date.Value));

            var data = await _noSqlRepository.FindAndModify<MessageSendCollection>(collectionName, filter, updadetes, cancellationToken);
        }
        public async Task UpdateMessageSendDetailCollectionStatus(int messageSendId, int messageSendDetailId, string statusName, CancellationToken cancellationToken)
        {
            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var filter = new ColumnItem("MessageSendDetailId", messageSendDetailId);
            var update = new ColumnItem("StatusSystemName", statusName);

            var data = await _noSqlRepository.FindAndModify<MessageSendCollection>(collectionName, filter, update, cancellationToken);
        }
        public async Task<ApplicationResult<MessageSendDetailCollection>> FindAndModifyStatusMessageSendDetailCollection(int messageSendId, string findStatus, string updateStatus, CancellationToken cancellationToken)
        {
            var filter = new ColumnItem("StatusSystemName", findStatus);
            var update = new ColumnItem("StatusSystemName", updateStatus);
            var order = new OrderItem("index", Constants.OrderType.ASC);

            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";

            var data = await _noSqlRepository.FindAndModify<MessageSendDetailCollection>(collectionName, filter, update, order, cancellationToken);
            if (data == null)
                return ApplicationResult<MessageSendDetailCollection>.Fail($"Could not be found data in no sql.Message Send Id : {messageSendId}, Status : {findStatus}");

            return ApplicationResult<MessageSendDetailCollection>.Success(data);
        }
        public async Task<ApplicationResult<MessageSendDetailCollection>> FindAndModifyStatusMessageSendDetailCollection(int messageSendId, int messageSendDetailContentId, string findStatus, string updateStatus, CancellationToken cancellationToken)
        {
            List<ColumnItem> filters = new List<ColumnItem>();
            filters.Add(new ColumnItem("MessageSendDetailContentId", messageSendDetailContentId));
            filters.Add(new ColumnItem("StatusSystemName", findStatus));

            var update = new ColumnItem("StatusSystemName", updateStatus);

            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";

            var data = await _noSqlRepository.FindAndModify<MessageSendDetailCollection>(collectionName, filters, update, cancellationToken);
            if (data == null)
                return ApplicationResult<MessageSendDetailCollection>.Fail($"Could not be found data in no sql.Message Send Id : {messageSendId}, MessageSendDetailContentId : {messageSendDetailContentId}");

            return ApplicationResult<MessageSendDetailCollection>.Success(data);
        }
        public async Task SetPdfCodeToMessageSendDetailCollection(int messageSendId, int messageSendDetailId, string code, CancellationToken cancellationToken)
        {
            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var filter = new ColumnItem("MessageSendDetailId", messageSendDetailId);
            var update = new ColumnItem("PdfCode", code);
            var data = await _noSqlRepository.FindAndModify<MessageSendDetailCollection>(collectionName, filter, update, cancellationToken);
        }
        public async Task SetContentIdToMessageSendDetailCollection(int messageSendId, int index, int contentId, CancellationToken cancellationToken)
        {
            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var filter = new ColumnItem("index", index);
            var update = new ColumnItem("MessageSendDetailContentId", contentId);
            var data = await _noSqlRepository.FindAndModify<MessageSendDetailCollection>(collectionName, filter, update, cancellationToken);
        }
        public async Task SetStatusToMessageSendDetailCollection(int messageSendId, int messageSendDetailId, string statusName, CancellationToken cancellationToken)
        {
            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var filter = new ColumnItem("MessageSendDetailId", messageSendDetailId);
            var update = new ColumnItem("StatusSystemName", statusName);
            var data = await _noSqlRepository.FindAndModify<MessageSendDetailCollection>(collectionName, filter, update, cancellationToken);
        }
        public async Task SetErrMsgToMessageSendDetailCollection(int messageSendId, int messageSendDetailId, string errMsg, CancellationToken cancellationToken)
        {
            await _hubContext.Clients.All.MessageSendDetailStatusUpdated(new Models.Hub.MessageSendDetailStatusHub(messageSendDetailId, MessageSendDetailStatusSystemName.Failed, errMsg));
            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var filter = new ColumnItem("MessageSendDetailId", messageSendDetailId);
            List<ColumnItem> updates = new List<ColumnItem>();
            updates.Add(new ColumnItem("ErrorMsg", errMsg));
            updates.Add(new ColumnItem("StatusSystemName", MessageSendDetailStatusSystemName.Failed));
            var data = await _noSqlRepository.FindAndModify<MessageSendDetailCollection>(collectionName, filter, updates, cancellationToken);
        }
        public async Task<long> GetMessageSendDetailCollectionCount(int messageSendId, CancellationToken cancellationToken)
        {
            string collectionName = $"{nameof(MessageSendDetailCollection)}-{messageSendId}";
            var count = await _noSqlRepository.GetCollectionCount(collectionName, cancellationToken);
            return count;
        }

    }
}
