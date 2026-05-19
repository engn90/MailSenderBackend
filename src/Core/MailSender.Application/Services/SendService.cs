using MailSender.Application.Contracts.Models.Events;
using MailSender.Application.Extensions;
using MailSender.Application.Handlers.Commands.MessageSend.ViewModel;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.File;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.MessageBroker;
using MailSender.Application.Models.Common;
using MailSender.Application.Models.NoSql.Collections;
using MailSender.Application.Models.Service;
using MailSender.Domain.Entities.Identity;
using MailSender.Domain.Entities.MailSender;
using static MailSender.Domain.Constants;

namespace MailSender.Application.Services
{
    public class SendService : ISendService
    {
        private readonly OutboxProcessor _outboxProcessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICsvProcess _csvProcess;
        private readonly IMessageService _messageService;
        private readonly IUserService _userService;
        private readonly INoSqlService _noSqlService;
        private readonly IAppLogger<SendService> _logger;
        
        public SendService(OutboxProcessor outboxProcessor, IUnitOfWork unitOfWork, ICsvProcess csvProcess, IMessageService messageService, 
            IUserService userService, INoSqlService noSqlService, IAppLogger<SendService> logger)
        {
            _outboxProcessor = outboxProcessor;
            _unitOfWork = unitOfWork;
            _csvProcess = csvProcess;
            _messageService = messageService;
            _userService = userService;
            _noSqlService = noSqlService;
            _logger = logger;
        }
        public async Task<ApplicationResult<Empty>> SendMessageSendStartedEvent(int messageSendId, CancellationToken cancellationToken)
        {
            var startedEvent = new MessageSendStartedEvent(messageSendId);
            await _outboxProcessor.SaveOutboxMessageAsync<MessageSendStartedEvent>(startedEvent);
            return ApplicationResult<Empty>.Success();
        }
        public async Task<ApplicationResult<Empty>> UploadMessageSendDataToNoSql(int messageSendId, CancellationToken cancellationToken)
        {
            var validateResult = await ValidateMessageSend(messageSendId, cancellationToken);
            if (!validateResult.Succeeded)
            {
                _logger.LogError(validateResult.UserMessage);
                await MessageSendSetFailed(messageSendId, cancellationToken, validateResult.UserMessage);
                return ApplicationResult<Empty>.Fail(validateResult.UserMessage);
            }

            var messageSendEntity = validateResult.Data;

            var getCollectionResult = await GetMessageSendCollection(messageSendEntity.Id, cancellationToken);
            if (!getCollectionResult.Succeeded)
            {
                _logger.LogError(getCollectionResult.UserMessage);
                await MessageSendSetFailed(messageSendId, cancellationToken, getCollectionResult.UserMessage);
                return ApplicationResult<Empty>.Fail(getCollectionResult.UserMessage);
            }

            var messageSendCollection = getCollectionResult.Data;
            var messageSendCollectionResult = await _noSqlService.AddMessageSendCollectionAsync(messageSendCollection, cancellationToken);
            if (!messageSendCollectionResult.Succeeded)
            {
                _logger.LogError(messageSendCollectionResult.UserMessage);
                await MessageSendSetFailed(messageSendId, cancellationToken, messageSendCollectionResult.UserMessage);
                return ApplicationResult<Empty>.Fail(messageSendCollectionResult.UserMessage);
            }

            var detailCollectionResult = await GetMessageSendDetailCollectionList(messageSendEntity, cancellationToken);
            if (!detailCollectionResult.Succeeded)
            {
                _logger.LogError(detailCollectionResult.UserMessage);
                await MessageSendSetFailed(messageSendId, cancellationToken, detailCollectionResult.UserMessage);
                return ApplicationResult<Empty>.Fail(detailCollectionResult.UserMessage);
            }

            var addMessageSendResult = await AddMessageSendDetail(detailCollectionResult.Data, cancellationToken);
            if (!addMessageSendResult.Succeeded)
            {
                _logger.LogError(addMessageSendResult.UserMessage);
                await MessageSendSetFailed(messageSendId, cancellationToken, addMessageSendResult.UserMessage);
                return ApplicationResult<Empty>.Fail(addMessageSendResult.UserMessage);
            }

            var noSqlServiceResult = await _noSqlService.AddMessageSendDetailListAsync(addMessageSendResult.Data, cancellationToken);
            if (!noSqlServiceResult.Succeeded)
            {
                _logger.LogError(noSqlServiceResult.UserMessage);
                await MessageSendSetFailed(messageSendId, cancellationToken, noSqlServiceResult.UserMessage);
                return ApplicationResult<Empty>.Fail(noSqlServiceResult.UserMessage);
            }

            var updResult = await _messageService.UpdateMessageSendStatus(messageSendEntity.Id, MessageSendStatusSystemName.Started, cancellationToken, messageSendCollection.StartDate);
            await SaveOutBoxMessageSendUploadedEvent(messageSendEntity.Id);

            return ApplicationResult<Empty>.Success();
        }
        public async Task<ApplicationResult<Empty>> ValidateUpdateMessageSend(int messageSendId, string updateStatusName, CancellationToken cancellationToken)
        {
            var getResult = await _noSqlService.GetMessageSendCollectionAsync(messageSendId, cancellationToken);
            if (!getResult.Succeeded)
                return ApplicationResult<Empty>.Fail(getResult.UserMessage);

            var collection = getResult.Data;

            if(updateStatusName == MessageSendStatusSystemName.Started && collection.StatusName == MessageSendStatusSystemName.Paused)
                return ApplicationResult<Empty>.Success();
            
            if(updateStatusName == MessageSendStatusSystemName.Paused)
            {
                List<string> availableList = new List<string> { MessageSendStatusSystemName.Initial, MessageSendStatusSystemName.Waiting, MessageSendStatusSystemName.Started };
                if(availableList.Contains(collection.StatusName))
                    return ApplicationResult<Empty>.Success();
            }

            return ApplicationResult<Empty>.Fail("Status is not available this process");
        }
        public async Task<ApplicationResult<Empty>> UpdateMessageSendStatus(int messageSendId, string statusName, CancellationToken cancellationToken)
        {
            await _noSqlService.UpdateMessageSendCollectionStaus(messageSendId, statusName, cancellationToken);
            var updResult = await _messageService.UpdateMessageSendStatus(messageSendId, statusName, cancellationToken);
            if (!updResult.Succeeded)
            {
                var messageSend = await _messageService.GetMessageSend(messageSendId, cancellationToken);
                if (messageSend.Succeeded)
                    await _noSqlService.UpdateMessageSendCollectionStaus(messageSendId, messageSend.Data.MessageSendStatus.SystemName, cancellationToken);

                return ApplicationResult<Empty>.Fail(updResult.UserMessage);
            }

            return ApplicationResult<Empty>.Success();
        }

        public async Task<ApplicationResult<Empty>> ValidateUpdateMessageSendDetail(int messageSendId, int messageSendDetailId, string updateStatusName, CancellationToken cancellationToken)
        {
            var getCollectionResult = await _noSqlService.GetMessageSendDetailCollection(messageSendId, messageSendDetailId, cancellationToken);
            if (!getCollectionResult.Succeeded)
                return ApplicationResult<Empty>.Fail(getCollectionResult.UserMessage);

            var collection = getCollectionResult.Data;
            if(updateStatusName == MessageSendDetailStatusSystemName.Paused || updateStatusName == MessageSendDetailStatusSystemName.Cancelled)
            {
                if (collection.StatusSystemName != MessageSendDetailStatusSystemName.Initial || collection.StatusSystemName != MessageSendDetailStatusSystemName.Generated)
                    return ApplicationResult<Empty>.Success();
            }

            if(updateStatusName == MessageSendDetailStatusSystemName.Start && collection.StatusSystemName == MessageSendDetailStatusSystemName.Paused)
                return ApplicationResult<Empty>.Success();

            return ApplicationResult<Empty>.Fail("Status is not available this process");
        }
        public async Task<ApplicationResult<Empty>> UpdateMessageSendDetailStatus(int messageSendId, int messageSendDetailId, string statusName, CancellationToken cancellationToken)
        {
            try
            {
                await _noSqlService.SetStatusToMessageSendDetailCollection(messageSendId, messageSendDetailId, statusName, cancellationToken);
                await _messageService.UpdateMessageSendDetailStatusAsync(messageSendDetailId, statusName, cancellationToken);
                return ApplicationResult<Empty>.Success();
            }
            catch (Exception ex)
            {
                string errMsg = $"Unhandled erro occured while updating message send detail.Error : {ex.Message}";
                return ApplicationResult<Empty>.Fail(errMsg);
            }
        }

        public async Task ReSendPendingMessageSend(int messageSendId, CancellationToken cancellation)
        {
            await SaveOutBoxMessageSendUploadedEvent(messageSendId);
            var result = await _noSqlService.GetMessageSendDetailCollectionByStatus(messageSendId, MessageSendDetailStatusSystemName.Generated, cancellation);
            if (result.Succeeded)
            {
                foreach (var item in result.Data)
                {
                    await SaveOutBoxContentCreatedEvent(item.MessageSendDetailContentId);
                }
            }
        }

        public async Task<ApplicationResult<Empty>> ReSendPendingMessageSendDetail(int messageSendId, int messageSendDetailId, CancellationToken cancellationToken)
        {
            var getCollectionResult = await _noSqlService.GetMessageSendDetailCollection(messageSendId, messageSendDetailId, cancellationToken);
            if (!getCollectionResult.Succeeded)
                return ApplicationResult<Empty>.Fail(getCollectionResult.UserMessage);

            var collection = getCollectionResult.Data;
            if(collection.MessageSendDetailContentId == 0)
            {
                await _noSqlService.UpdateMessageSendDetailCollectionStatus(messageSendId, messageSendDetailId, MessageSendDetailStatusSystemName.Initial, cancellationToken);
                await SaveOutBoxMessageSendUploadedEvent(messageSendId);
            }
            else
            {
                await _noSqlService.UpdateMessageSendDetailCollectionStatus(messageSendId, messageSendDetailId, MessageSendDetailStatusSystemName.Generated, cancellationToken);
                await SaveOutBoxContentCreatedEvent(collection.MessageSendDetailContentId);
            }

            return ApplicationResult<Empty>.Success();
        }
        private async Task SaveOutBoxMessageSendUploadedEvent(int messageSendId)
        {
            try
            {
                var uploadedEvent = new MessageSendUploadedEvent(messageSendId);
                await _outboxProcessor.SaveOutboxMessageAsync<MessageSendUploadedEvent>(uploadedEvent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occured while saving outbox. Even : {nameof(MessageSendUploadedEvent)}");
            }
        }
        private async Task SaveOutBoxContentCreatedEvent(int messageDetailContentId)
        {
            try
            {
                var evetMessage = new MessageSendDetailContentCreatedEvent(messageDetailContentId);
                await _outboxProcessor.SaveOutboxMessageAsync<MessageSendDetailContentCreatedEvent>(evetMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occured while saving outbox. Even : {nameof(MessageSendDetailContentCreatedEvent)}");
            }
        }
        private async Task MessageSendSetFailed(int messageSendId, CancellationToken cancellationToken, string? errMsg = null)
        {
            try
            {
                await _noSqlService.UpdateMessageSendCollectionStaus(messageSendId, MessageSendStatusSystemName.Failed, cancellationToken);
                var updResult = await _messageService.UpdateMessageSendStatus(messageSendId, MessageSendStatusSystemName.Failed, cancellationToken, errMsg: errMsg);

            }
            catch
            {

            }
        }
        private async Task<ApplicationResult<MessageSend>> ValidateMessageSend(int messageSendId, CancellationToken cancellationToken)
        {
            var messageSendRepo = _unitOfWork.GetRepositoryAsync<MessageSend>();
            var messageSendEntity = await messageSendRepo.SingleAsync(x => x.Id == messageSendId, disableTracking: false, cancellationToken: cancellationToken, includes: (x => x.MessageSendStatus));
            if (messageSendEntity == null)
                return ApplicationResult<MessageSend>.Fail($"Could not be found message send entity.Message Send Id : {messageSendId}");

            if (string.IsNullOrEmpty(messageSendEntity.UploadedFilePath))
                return ApplicationResult<MessageSend>.Fail($"Could not be found file path.Message Send Id : {messageSendId}");

            var messageSendStatusSystemName = messageSendEntity.MessageSendStatus.SystemName;
            if (messageSendStatusSystemName != MessageSendStatusSystemName.Waiting && messageSendStatusSystemName != MessageSendStatusSystemName.Scheduled)
                return ApplicationResult<MessageSend>.Fail($"Status is not available for sending.Message Send Id : {messageSendId},Status : {messageSendStatusSystemName}");

            return ApplicationResult<MessageSend>.Success(messageSendEntity);
        }
        private async Task<ApplicationResult<MessageSendCollection>> GetMessageSendCollection(int messageSendId, CancellationToken cancellation)
        {
            var statusId = await _messageService.GetMessageSendStatusId(MessageSendStatusSystemName.Started, cancellation);
            if (statusId == 0)
                return ApplicationResult<MessageSendCollection>.Fail($"Could not be foun status.Status Name : ${MessageSendStatusSystemName.Started}");

            var collection = new MessageSendCollection()
            {
                MessageSendId = messageSendId,
                StatusId = statusId,
                StatusName = MessageSendStatusSystemName.Started,
                StartDate = DateTime.Now
            };

            return ApplicationResult<MessageSendCollection>.Success(collection);
        }
        private async Task<ApplicationResult<List<MessageSendDetailCollection>>> AddMessageSendDetail(List<MessageSendDetailCollection> collectionList, CancellationToken cancellation)
        {
            List<MessageSendDetailCollection> newCollectionList = new List<MessageSendDetailCollection>();
            try
            {
                await _unitOfWork.StartTransaction(cancellation);

                var messageSendDetailRepo = _unitOfWork.GetRepositoryAsync<MessageSendDetail>();
                int failedStatusId = await _messageService.GetMessageSendDetailStatusId(MessageSendDetailStatusSystemName.Failed);
                int initStatusId = await _messageService.GetMessageSendDetailStatusId(MessageSendDetailStatusSystemName.Initial);

                foreach (var collection in collectionList)
                {
                    var entity = new MessageSendDetail()
                    {
                        MessageSendId = collection.MessageSendId,
                        MessageSendDetailStatusId = collection.StatusSystemName == MessageSendDetailStatusSystemName.Failed ? failedStatusId : initStatusId,
                        FirstName = collection.FirstName,
                        LastName = collection.LastName,
                        CellPhone = collection.CellPhone,
                        Email = collection.Email,
                        ErrorMessage = collection.ErrorMsg
                    };

                    var addedEntity = await messageSendDetailRepo.AddAsync(entity, cancellation);
                    await _unitOfWork.SaveChangesAsync(cancellation);

                    collection.MessageSendDetailId = addedEntity.Id;
                    newCollectionList.Add(collection);
                }
                await _unitOfWork.CloseTransaction(cancellation);
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransaction(cancellation);
                return ApplicationResult<List<MessageSendDetailCollection>>.Fail($"Error occured while saving {nameof(MessageSendDetail)} entity");
            }

            return ApplicationResult<List<MessageSendDetailCollection>>.Success(newCollectionList);

        }
        private async Task<ApplicationResult<List<MessageSendDetailCollection>>> GetMessageSendDetailCollectionList(MessageSend messageSend, CancellationToken cancellationToken)
        {
            string errMsg = String.Empty;
            var headers = _csvProcess.GetColumnHeaders(messageSend.UploadedFilePath, out errMsg);
            if (!string.IsNullOrEmpty(errMsg))
                return ApplicationResult<List<MessageSendDetailCollection>>.Fail($"{errMsg}.Message Send Id : {messageSend.Id}");

            if (headers == null || headers.Count == 0)
                return ApplicationResult<List<MessageSendDetailCollection>>.Fail($"Could not be found column headers.File Path : {messageSend.UploadedFilePath}");

            string userNameHeader = "username".GetSmiliarString(headers);
            if (string.IsNullOrEmpty(userNameHeader))
                return ApplicationResult<List<MessageSendDetailCollection>>.Fail($"Could not be found userName in csv file.File path : {messageSend.UploadedFilePath}");

            var records = _csvProcess.GetRecords(messageSend.UploadedFilePath, out errMsg);
            if (!string.IsNullOrEmpty(errMsg))
                return ApplicationResult<List<MessageSendDetailCollection>>.Fail($"{errMsg}.Message Send Id : {messageSend.Id}");

            if (records == null || records.Count == 0)
                return ApplicationResult<List<MessageSendDetailCollection>>.Fail($"Could not be found any data.File Path : {messageSend.UploadedFilePath}");

            var columnMappings = await _messageService.GetMappedColumns(messageSend.Id, cancellationToken);
            if (columnMappings == null || columnMappings.Count == 0)
                return ApplicationResult<List<MessageSendDetailCollection>>.Fail($"Could not be found column mapping.Message Send Id : {messageSend.Id}");

            int userNameAttrId = await GetUserNameAttributeId(cancellationToken);
            if (userNameAttrId == 0)
                return ApplicationResult<List<MessageSendDetailCollection>>.Fail($"Could not be found default user name attribute Id.");

            List<MessageSendDetailCollection> list = new List<MessageSendDetailCollection>();
            foreach (var record in records)
            {
                if (!record.ContainsKey(userNameHeader))
                {
                    list.Add(new MessageSendDetailCollection(messageSend.Id, "Could not be found user name"));
                    continue;
                }

                string userName = record[userNameHeader];
                if (string.IsNullOrEmpty(userName))
                {
                    list.Add(new MessageSendDetailCollection(messageSend.Id, "Could not be found user name"));
                    continue;
                }
                userName = userName.Trim();

                var collection = await GetMessageSendDetailCollection(record, userName, userNameAttrId, messageSend, columnMappings, cancellationToken);
                list.Add(collection);
            }

            return ApplicationResult<List<MessageSendDetailCollection>>.Success(list);
        }
        private async Task<MessageSendDetailCollection> GetMessageSendDetailCollection(Dictionary<string, string> record, string userName, int userNameAttrId, MessageSend messageSend, List<ColumnMapping> columnMappings, CancellationToken cancellation)
        {
            var collection = new MessageSendDetailCollection(messageSend.Id, messageSend.MessageGroupId);
            if (string.IsNullOrEmpty(userName))
            {
                collection.ErrorMsg = "Could not be found user name";
                return collection;
            }

            var userResult = await GetUser(userName, cancellation);
            if (!userResult.Succeeded)
            {
                collection.ErrorMsg = userResult.UserMessage;
                return collection;

            }

            var user = userResult.Data;

            collection.FirstName = user.FirstName;
            collection.LastName = user.LastName;
            collection.Email = user.Email;
            collection.CellPhone = user.PhoneNumber;


            string errMsg = String.Empty;
            collection.AttributeMappings = GetAttributeMapping(record, out errMsg, columnMappings);
            if (!string.IsNullOrEmpty(errMsg))
            {
                collection.StatusSystemName = MessageSendDetailStatusSystemName.Failed;
                collection.ErrorMsg = errMsg;
            }
            else
                collection.StatusSystemName = MessageSendDetailStatusSystemName.Initial;

            collection.AttributeMappings.Add(new AttributeMapping
            {
                AttributeId = userNameAttrId,
                AttributeName = DefaultAttributeName.UserName,
                AttributeValue = $"{user.FirstName} {user.LastName}"
            });

            return collection;
        }
        private List<AttributeMapping> GetAttributeMapping(Dictionary<string, string> record, out string errMsg, List<ColumnMapping> columnMappings)
        {
            errMsg = String.Empty;
            List<AttributeMapping> attributeMappings = new List<AttributeMapping>();
            foreach (var columnMapping in columnMappings)
            {
                if (!record.ContainsKey(columnMapping.HeaderName))
                {
                    errMsg = $"Could not be found column value.Column header :{columnMapping.HeaderName}";
                    continue;
                }

                string columnValue = record[columnMapping.HeaderName];
                if (string.IsNullOrEmpty(columnValue))
                {
                    errMsg = $"Could not be found column value.Column header :{columnMapping.HeaderName}";
                    continue;
                }

                var attrMapping = new AttributeMapping()
                {
                    AttributeId = columnMapping.Attribute.Id,
                    AttributeName = columnMapping.Attribute.Name,
                    AttributeValue = columnValue.Trim()
                };

                attributeMappings.Add(attrMapping);
            }
            return attributeMappings;
        }
        private async Task<ApplicationResult<User>> GetUser(string userName, CancellationToken cancellation)
        {
            try
            {
                var userResult = await _userService.GetUserByUserName(userName, cancellation);
                if (!userResult.Succeeded)
                    return ApplicationResult<User>.Fail($"Could not be found user.User name :{userName}");

                return ApplicationResult<User>.Success(userResult.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occured while getting user.User name :{userName}");
                return ApplicationResult<User>.Fail("Error occured while getting user data");
            }
        }

        public async Task<int> GetUserNameAttributeId(CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Attribute>();
            var entity = await repo.SingleAsync(x => x.Name == DefaultAttributeName.UserName);
            if (entity != null)
                return entity.Id;

            return 0;
        }
    }
}
