using MailSender.Application.Handlers.Commands.MessageGroup.RequestModel;
using MailSender.Application.Handlers.Commands.MessageSend.RequestModels;
using MailSender.Application.Handlers.Commands.MessageSend.ViewModel;
using MailSender.Application.Hubs;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MailSender.Application.Models.Hub;
using MailSender.Domain.Entities.MailSender;
using Microsoft.AspNetCore.SignalR;
using static MailSender.Domain.Constants;

namespace MailSender.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAppLogger<MessageService> _appLogger;
        private readonly IHubContext<MessageSendHub, IMessageSendHub> _hubContext;
        private readonly INoSqlService _noSqlService;
        public MessageService(IUnitOfWork unitOfWork, IAppLogger<MessageService> appLogger, INoSqlService noSqlService, IHubContext<MessageSendHub, IMessageSendHub> hubContext)
        {
            _unitOfWork = unitOfWork;
            _appLogger = appLogger;
            _hubContext = hubContext;
            _noSqlService = noSqlService;
        }

        public async Task<ApplicationResult<Empty>> AddMessageGroupAsync(SaveMessageGroupCommandRequest request, CancellationToken cancellationToken)
        {
            var messageGroupRepo = _unitOfWork.GetRepositoryAsync<MessageGroup>();
            var messageGroupTempRepo = _unitOfWork.GetRepositoryAsync<MessageGroupTemplate>();

            try
            {
                await _unitOfWork.StartTransaction(cancellationToken);

                #region Message Group Add
                var newMessageGroup = new MessageGroup()
                {
                    Name = request.Name,
                    IsDefault = request.IsDefault
                };

                await messageGroupRepo.AddAsync(newMessageGroup, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                #endregion

                if (request.IsDefault)
                {
                    await CheckAndRemoveDefaultAsync(newMessageGroup.Id, cancellationToken);
                }

                #region Message Group Template Add
                request.Id = newMessageGroup.Id;
                await AddMessageGroupTemplateAsync(request, cancellationToken);
                #endregion


                await _unitOfWork.CloseTransaction(cancellationToken);
                return ApplicationResult<Empty>.Success();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransaction(cancellationToken);
                _appLogger.LogError(ex, "Transaction error");
                return ApplicationResult<Empty>.Fail();
            }
        }
        public async Task<ApplicationResult<Empty>> UpdateMessageGroupAsync(SaveMessageGroupCommandRequest request, CancellationToken cancellationToken)
        {
            if (request.Id == 0)
                return ApplicationResult<Empty>.Fail();

            var messageGroupRepo = _unitOfWork.GetRepositoryAsync<MessageGroup>();
            var messageGroupTempRepo = _unitOfWork.GetRepositoryAsync<MessageGroupTemplate>();

            try
            {
                await _unitOfWork.StartTransaction(cancellationToken);

                var messageGroup = await messageGroupRepo.SingleAsync(x => x.Id == request.Id, disableTracking: false, cancellationToken: cancellationToken);
                if (messageGroup == null)
                    return ApplicationResult<Empty>.NotFound();

                #region Message Group
                messageGroup.Name = request.Name;
                messageGroup.IsDefault = request.IsDefault;
                await messageGroupRepo.UpdateAsync(messageGroup, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                #endregion

                if (request.IsDefault)
                {
                    await CheckAndRemoveDefaultAsync(messageGroup.Id, cancellationToken);
                }

                #region Message Group Template
                var oldMessageGroupTemps = await messageGroupTempRepo.GetListAsync(x => x.MessageGroupId == request.Id, cancellationToken: cancellationToken);
                if (oldMessageGroupTemps != null && oldMessageGroupTemps.Count > 0)
                {
                    await messageGroupTempRepo.DeleteAsync(oldMessageGroupTemps, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }

                await AddMessageGroupTemplateAsync(request, cancellationToken);
                #endregion

                await _unitOfWork.CloseTransaction(cancellationToken);

                return ApplicationResult<Empty>.Success();
            }
            catch (Exception ex)
            {
                _appLogger.LogError(ex, "Transaction error");
                await _unitOfWork.RollbackTransaction(cancellationToken);
                return ApplicationResult<Empty>.Fail();
            }
        }
        public async Task<ApplicationResult<int>> AddMessageSendAsync(AddMessageSendCommandRequest request, CancellationToken cancellationToken)
        {
            int statusId = await GetMessageSendStatusId(MessageSendStatusSystemName.Initial, cancellationToken);
            if (statusId == 0)
                return ApplicationResult<int>.Fail($"Could not be found message send status. Status system name : {MessageSendStatusSystemName.Initial}");

            var messageSendRepo = _unitOfWork.GetRepositoryAsync<MessageSend>();

            var entity = new MessageSend()
            {
                MessageGroupId = request.MessageGroupId,
                UploadedFilePath = request.FilePath,
                MessageSendStatusId = statusId,
                ScheduleCron = "" // nullable olacak
            };

            await messageSendRepo.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApplicationResult<int>.Success(entity.Id);
        }
        public async Task<List<Domain.Entities.MailSender.Attribute>> GetMessageGroupAttributes(int messageGroupId, CancellationToken cancellationToken)
        {
            var attrRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Attribute>();

            IQueryable<Domain.Entities.MailSender.Attribute> attributes = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Attribute>().TableNoTracking;
            IQueryable<TemplateAttribute> templateAttributes = _unitOfWork.GetRepositoryAsync<TemplateAttribute>().TableNoTracking;
            IQueryable<MessageGroupTemplate> messageGroupTemplates = _unitOfWork.GetRepositoryAsync<MessageGroupTemplate>().TableNoTracking;

            var getMessageGroupAttrQuery = (from attr in attributes
                                            join tempAttr in templateAttributes on attr.Id equals tempAttr.AttributeId
                                            join msgTemp in messageGroupTemplates on tempAttr.TemplateId equals msgTemp.TemplateId
                                            where msgTemp.MessageGroupId == messageGroupId
                                            select attr).Distinct();

            return await attrRepo.ExecuteQueryAsync(getMessageGroupAttrQuery, cancellationToken);
        }
        public async Task<ApplicationResult<MessageSend>> AddMappedColumns(AddMappedColumnsCommandRequest request, CancellationToken cancellationToken)
        {
            var messageSendRepo = _unitOfWork.GetRepositoryAsync<MessageSend>();
            var mappedColumnRepo = _unitOfWork.GetRepositoryAsync<MappedColumns>();

            if (request.ColumnMappingList == null || request.ColumnMappingList.Count == 0)
                return ApplicationResult<MessageSend>.Fail($"Could not be found mapping list data");

            var messageSendEntity = await messageSendRepo.SingleAsync(x => x.Id == request.MessageSendId, null, false, cancellationToken);
            if (messageSendEntity == null)
                return ApplicationResult<MessageSend>.Fail($"Could not be found message send. Id :{request.MessageSendId}");


            List<MappedColumns> mappedColumns = new List<MappedColumns>();
            foreach (var mapping in request.ColumnMappingList)
            {
                var entity = new MappedColumns()
                {
                    MessageSendId = request.MessageSendId,
                    AttributeId = mapping.AttributeId,
                    ColumnName = mapping.ColumnName
                };

                mappedColumns.Add(entity);
            }

            try
            {
                await _unitOfWork.StartTransaction(cancellationToken);

                await mappedColumnRepo.AddAsync(mappedColumns, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var updStatusResult = await UpdateMessageSendStatus(request.MessageSendId, MessageSendStatusSystemName.MappedColumns, cancellationToken);
                if (!updStatusResult.Succeeded)
                {
                    await _unitOfWork.RollbackTransaction(cancellationToken);
                    return ApplicationResult<MessageSend>.Fail(updStatusResult.UserMessage);
                }

                await _unitOfWork.CloseTransaction(cancellationToken);

                return ApplicationResult<MessageSend>.Success(messageSendEntity);
            }
            catch (Exception ex)
            {
                _appLogger.LogError(ex, "Transaction error");
                await _unitOfWork.RollbackTransaction(cancellationToken);
                return ApplicationResult<MessageSend>.Fail();
            }

        }
        public async Task<ApplicationResult<AddMappedColumnsVM>> GetMappedColumnVM(AddMappedColumnsCommandRequest request, MessageSend messageSend, CancellationToken cancellationToken)
        {
            var messageGroupTemplateRepo = _unitOfWork.GetRepositoryAsync<MessageGroupTemplate>();
            var resultData = await messageGroupTemplateRepo
                .GetListAsync(x => x.MessageGroupId == messageSend.MessageGroupId, null, 0, true, cancellationToken, (x => x.Template), (x => x.MessageGroup));

            if (resultData == null || resultData.Count == 0)
                return ApplicationResult<AddMappedColumnsVM>.Fail("Could not be found message group template data");

            var messageGroupEntity = resultData.First().MessageGroup;

            string fileName = Path.GetFileName(messageSend.UploadedFilePath);

            var viewModel = new AddMappedColumnsVM()
            {
                MessageSendId = messageSend.Id,
                FileName = fileName,
                MessageGroupName = messageGroupEntity.Name
            };

            var templateTypeRepo = _unitOfWork.GetRepositoryAsync<TemplateType>();
            var templateTypeList = await templateTypeRepo.GetAllAsync(cancellationToken: cancellationToken);
            var mailType = templateTypeList.First(x => x.SystemName == TemplateTypeSystemName.Mail);
            var smsType = templateTypeList.First(x => x.SystemName == TemplateTypeSystemName.Sms);
            var attachmentType = templateTypeList.First(x => x.SystemName == TemplateTypeSystemName.Attachment);

            var mailTemplate = resultData.First(x => x.Template.TemplateTypeId == mailType.Id);
            var smsTemplate = resultData.First(x => x.Template.TemplateTypeId == smsType.Id);
            var attachTemplate = resultData.First(x => x.Template.TemplateTypeId == attachmentType.Id);

            viewModel.MailTemplateId = mailTemplate.TemplateId;
            viewModel.MailTemplateName = mailTemplate.Template.Name;

            viewModel.SmsTemplateId = smsTemplate.TemplateId;
            viewModel.SmsTemplateName = smsTemplate.Template.Name;

            viewModel.AttachmentTemplateId = attachTemplate.TemplateId;
            viewModel.AttachmentTemplateName = attachTemplate.Template.Name;

            var mappings = await GetMappedColumns(messageSend.Id, cancellationToken);
            if (mappings != null)
                viewModel.ColumnMappings = mappings;

            return ApplicationResult<AddMappedColumnsVM>.Success(viewModel);
        }
        public async Task CheckMessageSendIsCompleted(int messageSendId, CancellationToken cancellationToken)
        {
            var isCompleted = await _noSqlService.IsCompletedMessageSendCollectionAsync(messageSendId, cancellationToken);
            if (isCompleted)
            {
                var competedDate = DateTime.Now;
                var updResult = UpdateMessageSendStatus(messageSendId, MessageSendStatusSystemName.Completed, cancellationToken, competedDate);
                await _noSqlService.UpdateMessageSendCollectionStaus(messageSendId, MessageSendStatusSystemName.Completed, cancellationToken, competedDate);
            }
        }
        public async Task<ApplicationResult<Empty>> UpdateMessageSendStatus(int messageSendId, string systemName, CancellationToken cancellationToken, DateTime? date = null, string? errMsg = null)
        {
            var messageSendRepo = _unitOfWork.GetRepositoryAsync<MessageSend>();
            var messageSendEntity = await messageSendRepo.SingleAsync(x => x.Id == messageSendId, null, false, cancellationToken);
            if (messageSendEntity == null)
                return ApplicationResult<Empty>.Fail($"Could not be found message send. Id :{messageSendId}");

            int statusId = await GetMessageSendStatusId(systemName, cancellationToken);
            if (statusId == 0)
                return ApplicationResult<Empty>.Fail($"Could not be found message send status. Status system name : {systemName}");

            messageSendEntity.MessageSendStatusId = statusId;
            if (systemName == MessageSendStatusSystemName.Started && date.HasValue)
            {
                messageSendEntity.StartTime = date.Value;
            }
            else if (systemName == MessageSendStatusSystemName.Completed && date.HasValue)
            {
                messageSendEntity.EndTime = date.Value;
            }

            if (!string.IsNullOrEmpty(errMsg))
            {
                messageSendEntity.ErrorMessage = errMsg;
            }
            await messageSendRepo.UpdateAsync(messageSendEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);


            var hubModel = new MessageSendStatusHub()
            {
                MessageSendId = messageSendId,
                StatusName = systemName,
                StartTime = messageSendEntity.StartTime,
                EndTime = messageSendEntity.EndTime,
                ErrorMessage = messageSendEntity.ErrorMessage
            };
            await _hubContext.Clients.All.MessageSendStatusUpdated(hubModel);

            return ApplicationResult<Empty>.Success();
        }
        public async Task<ApplicationResult<Empty>> UpdateMessageSendDetailStatusAsync(int messageSendDetailId, string systemName, CancellationToken cancellationToken, string? errMsg = null)
        {
            var statusId = await GetMessageSendDetailStatusId(systemName);
            if (statusId == 0)
                return ApplicationResult<Empty>.Fail($"Could not be found message send detail status. Status system name : {systemName}");

            var messageSendDetailRepo = _unitOfWork.GetRepositoryAsync<MessageSendDetail>();
            var entity = await messageSendDetailRepo.SingleAsync(x => x.Id == messageSendDetailId, disableTracking: false);
            if (entity == null)
                return ApplicationResult<Empty>.Fail($"Could not be found message send detail. Id :{messageSendDetailId}");

            entity.MessageSendDetailStatusId = statusId;
            if (!string.IsNullOrEmpty(errMsg))
            {
                entity.ErrorMessage = errMsg;
            }

            await messageSendDetailRepo.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return ApplicationResult<Empty>.Success();

        }
        public async Task<int> GetMessageSendStatusId(string statusSystemName, CancellationToken cancellationToken)
        {
            try
            {
                var messageSendStatusRepo = _unitOfWork.GetRepositoryAsync<MessageSendStatus>();
                var entity = await messageSendStatusRepo.SingleAsync(x => x.SystemName == statusSystemName, cancellationToken: cancellationToken);
                return entity.Id;
            }
            catch
            {
                return 0;
            }
        }
        public async Task<int> GetMessageSendDetailStatusId(string systemName)
        {
            try
            {
                var messageSendSDetailtatusRepo = _unitOfWork.GetRepositoryAsync<MessageSendDetailStatus>();
                var entity = await messageSendSDetailtatusRepo.SingleAsync(x => x.SystemName == systemName);
                return entity.Id;
            }
            catch
            {
                return 0;
            }
        }
        public async Task<List<ColumnMapping>> GetMappedColumns(int messageSendId, CancellationToken cancellationToken)
        {
            var mappedColumnRepo = _unitOfWork.GetRepositoryAsync<MappedColumns>();
            var resultData = await mappedColumnRepo.
                GetListAsync(x => x.MessageSendId == messageSendId, cancellationToken: cancellationToken, includes: (x => x.Attribute));
            if (resultData == null || resultData.Count == 0)
                return null;

            List<ColumnMapping> mappings = new List<ColumnMapping>();
            foreach (var data in resultData)
            {
                ColumnMapping mapping = new ColumnMapping(data.ColumnName);
                mapping.Attribute = new Handlers.Queries.Attribute.Dto.AttributeDto()
                {
                    Id = data.AttributeId,
                    Name = data.Attribute.Name
                };

                mappings.Add(mapping);
            }

            return mappings;
        }
       public async Task<ApplicationResult<MessageSend>> GetMessageSend(int messageSendId, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.GetRepositoryAsync<MessageSend>();
            var entity = await repo.SingleAsync(x => x.Id == messageSendId, includes: (x => x.MessageSendStatus));
            if (entity == null)
                return ApplicationResult<MessageSend>.Fail($"Could not be foun message send.Id {messageSendId}");

            return ApplicationResult<MessageSend>.Success(entity);
        }
        public async Task<ApplicationResult<List<MessageSend>>> GetMessageSendListAsync(CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.GetRepositoryAsync<MessageSend>();
            var entityList = await repo.GetAllAsync(x => x.OrderByDescending(y => y.Id), 0, true, cancellationToken, (x => x.MessageGroup),(x=>x.MessageSendStatus));

            if (entityList == null || entityList.Count == 0)
                return ApplicationResult<List<MessageSend>>.Fail("Could not be found message send");

            var list = entityList.ToList();

            return ApplicationResult<List<MessageSend>>.Success(list);
        }
        private async Task CheckAndRemoveDefaultAsync(int messageGroupId, CancellationToken cancellationToken)
        {
            var messageGroupRepo = _unitOfWork.GetRepositoryAsync<MessageGroup>();
            var oldDefaultEntity = await messageGroupRepo.SingleAsync(x => x.IsDefault == true && x.Id != messageGroupId, disableTracking: false, cancellationToken: cancellationToken);
            if (oldDefaultEntity == null)
                return;

            oldDefaultEntity.IsDefault = false;
            await messageGroupRepo.UpdateAsync(oldDefaultEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        private async Task AddMessageGroupTemplateAsync(SaveMessageGroupCommandRequest request, CancellationToken cancellationToken)
        {
            var messageGroupTempRepo = _unitOfWork.GetRepositoryAsync<MessageGroupTemplate>();
            List<MessageGroupTemplate> messageGroupTempList = new List<MessageGroupTemplate>();

            var mailTemp = new MessageGroupTemplate()
            {
                MessageGroupId = request.Id,
                TemplateId = request.MailTemplateId
            };
            messageGroupTempList.Add(mailTemp);

            var smsTemp = new MessageGroupTemplate()
            {
                MessageGroupId = request.Id,
                TemplateId = request.SmsTemplateId
            };
            messageGroupTempList.Add(smsTemp);

            var attachTemp = new MessageGroupTemplate()
            {
                MessageGroupId = request.Id,
                TemplateId = request.AttachmentTemplateId
            };
            messageGroupTempList.Add(attachTemp);

            await messageGroupTempRepo.AddAsync(messageGroupTempList, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
