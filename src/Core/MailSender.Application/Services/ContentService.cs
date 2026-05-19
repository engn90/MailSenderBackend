using HtmlRendererCore.PdfSharp;
using MailSender.Application.Contracts.Models.Events;
using MailSender.Application.Exceptions;
using MailSender.Application.Extensions;
using MailSender.Application.Helper;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.MessageBroker;
using MailSender.Application.Models.Common;
using MailSender.Application.Models.NoSql.Collections;
using MailSender.Domain.Entities.MailSender;
using Microsoft.Extensions.Hosting;
using PdfSharpCore.Pdf.Security;
using PdfSharpCore.Pdf;
using static MailSender.Domain.Constants;
using Microsoft.AspNetCore.SignalR;
using MailSender.Application.Hubs;

namespace MailSender.Application.Services
{
    public class ContentService : IContentService
    {
        private readonly INoSqlService _noSqlService;
        private readonly IMessageService _messageService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly OutboxProcessor _outboxProcessor;
        private readonly IHostEnvironment _hostingEnvironment;
        private readonly IAppLogger<ContentService> _logger;
        private readonly IHubContext<MessageSendHub, IMessageSendHub> _hubContext;
        public ContentService(INoSqlService noSqlService, IUnitOfWork unitOfWork, IMessageService messageService, OutboxProcessor outboxProcessor, IHostEnvironment environment, 
            IAppLogger<ContentService> logger, IHubContext<MessageSendHub, IMessageSendHub> hubContext)
        {
            _noSqlService = noSqlService;
            _unitOfWork = unitOfWork;
            _outboxProcessor = outboxProcessor;
            _hostingEnvironment = environment;
            _logger = logger;
            _hubContext = hubContext;
            _messageService = messageService;
        }

        public async Task<ApplicationResult<Empty>> GenerateContents(int messageSendId, CancellationToken cancellationToken)
        {

            var detailCount = await _noSqlService.GetMessageSendDetailCollectionCount(messageSendId, cancellationToken);
            if (detailCount == 0)
                return ApplicationResult<Empty>.Fail("Could not be found message send detail collection in no sql");

            var generatedStatusId = await GetMessageSendStatusId(MessageSendDetailStatusSystemName.Generated, cancellationToken);
            var failedStatusId = await GetMessageSendStatusId(MessageSendDetailStatusSystemName.Failed, cancellationToken);

            int index = 0;
            while (index < detailCount)
            {
                bool isValidMessageSend = await _noSqlService.CheckMessageSend(messageSendId, MessageSendStatusSystemName.Started, cancellationToken);
                if (!isValidMessageSend)
                    break;

                string findStatus = MessageSendDetailStatusSystemName.Initial;
                string updateStatus = MessageSendDetailStatusSystemName.Generated;
               

                var getDetailCollectionResult = await _noSqlService
                    .FindAndModifyStatusMessageSendDetailCollection(messageSendId, findStatus, updateStatus, cancellationToken);

                if (!getDetailCollectionResult.Succeeded)
                {
                    index++;
                    continue;
                }

                var messageSendDetail = getDetailCollectionResult.Data;
                index = messageSendDetail.index - 1;

                await _hubContext.Clients.All.MessageSendDetailStatusUpdated(new Models.Hub.MessageSendDetailStatusHub(messageSendDetail.MessageSendDetailId, MessageSendDetailStatusSystemName.Generated));
                var validateResult = ValidateMessageSendDetailCollection(messageSendDetail);
                if (!validateResult.Succeeded)
                {
                    messageSendDetail.ErrorMsg = validateResult.UserMessage;
                    await _noSqlService.SetErrMsgToMessageSendDetailCollection(messageSendId, messageSendDetail.MessageSendDetailId, validateResult.UserMessage, cancellationToken);
                    await SetErrMsgMessageSendDetail(messageSendDetail, failedStatusId, cancellationToken);
                    await _messageService.CheckMessageSendIsCompleted(messageSendDetail.MessageSendId, cancellationToken);
                    index++;
                    continue;
                }

                var getMgTempResult = await GetMessageGroupTemplatesAsync(messageSendDetail.MessageGroupId, cancellationToken);
                if (!getMgTempResult.Succeeded)
                {
                    string errMsg = "Could not be found defined templates";
                    messageSendDetail.ErrorMsg = errMsg;
                    await _noSqlService.SetErrMsgToMessageSendDetailCollection(messageSendId, messageSendDetail.MessageSendDetailId, errMsg, cancellationToken);
                    await SetErrMsgMessageSendDetail(messageSendDetail, failedStatusId, cancellationToken);
                    await _messageService.CheckMessageSendIsCompleted(messageSendDetail.MessageSendId, cancellationToken);
                    index++;
                    continue;
                }

                var mgTemplates = getMgTempResult.Data;

                bool hasError = false;
                string mailContent = String.Empty;
                string smsContent = String.Empty;
                string attachmentContent = String.Empty;
                var verificationCode = GenerateVerificationCode.Compute(6);
                foreach (var item in mgTemplates)
                {
                    var getTempResult = await GetTemplateAsync(item.TemplateId, cancellationToken);
                    if (!getTempResult.Succeeded)
                    {
                        hasError = true;
                        messageSendDetail.ErrorMsg = getMgTempResult.UserMessage;
                        await _noSqlService.SetErrMsgToMessageSendDetailCollection(messageSendId, messageSendDetail.MessageSendDetailId, getTempResult.UserMessage, cancellationToken);
                        await SetErrMsgMessageSendDetail(messageSendDetail, failedStatusId, cancellationToken);
                        await _messageService.CheckMessageSendIsCompleted(messageSendDetail.MessageSendId, cancellationToken);
                        break;
                    }

                    var template = getTempResult.Data;
                    var contentResult = GetContent(messageSendDetail, template);
                    if (!contentResult.Succeeded)
                    {
                        hasError = true;
                        messageSendDetail.ErrorMsg = contentResult.UserMessage;
                        await _noSqlService.SetErrMsgToMessageSendDetailCollection(messageSendId, messageSendDetail.MessageSendDetailId, contentResult.UserMessage, cancellationToken);
                        await SetErrMsgMessageSendDetail(messageSendDetail, failedStatusId, cancellationToken);
                        await _messageService.CheckMessageSendIsCompleted(messageSendDetail.MessageSendId, cancellationToken);
                        break;
                    }


                    var content = contentResult.Data;
                    switch (template.TemplateType.SystemName)
                    {
                        case TemplateTypeSystemName.Mail:
                            mailContent = content;
                            break;
                        case TemplateTypeSystemName.Sms:
                            smsContent = $"{content} : {verificationCode}";
                            break;
                        case TemplateTypeSystemName.Attachment:
                            attachmentContent = content;
                            break;
                        default:
                            break;
                    }
                }

                if (hasError)
                {
                    index++;
                    continue;
                }

                string contentErrMsg = String.Empty;
                if (string.IsNullOrEmpty(mailContent))
                    contentErrMsg += "Mail content can not generated";
                if (string.IsNullOrEmpty(smsContent))
                    contentErrMsg += "Sms content can not generated";
                if (string.IsNullOrEmpty(attachmentContent))
                    contentErrMsg += "Attachment content can not generated";

                if (!string.IsNullOrEmpty(contentErrMsg))
                {
                    messageSendDetail.ErrorMsg = contentErrMsg;
                    await _noSqlService.SetErrMsgToMessageSendDetailCollection(messageSendId, messageSendDetail.MessageSendDetailId, contentErrMsg, cancellationToken);
                    await SetErrMsgMessageSendDetail(messageSendDetail, failedStatusId, cancellationToken);
                    await _messageService.CheckMessageSendIsCompleted(messageSendDetail.MessageSendId, cancellationToken);
                    index++;
                    continue;
                }

                string attachPath = GetPdfPath(verificationCode, attachmentContent);

                var saveResult = await SaveTransactionalMessageSendDetail(messageSendDetail, mailContent, smsContent, attachPath, generatedStatusId, verificationCode, cancellationToken);
                if (!saveResult.Succeeded)
                {
                    await _noSqlService.SetErrMsgToMessageSendDetailCollection(messageSendId, messageSendDetail.MessageSendDetailId, saveResult.UserMessage, cancellationToken);
                    await _messageService.CheckMessageSendIsCompleted(messageSendDetail.MessageSendId, cancellationToken);
                    index++;
                    continue;
                }

                await _noSqlService.SetPdfCodeToMessageSendDetailCollection(messageSendId, messageSendDetail.MessageSendDetailId, verificationCode, cancellationToken);

                int messageSendDetailContentId = saveResult.Data;
                await _noSqlService.SetContentIdToMessageSendDetailCollection(messageSendId, messageSendDetail.index, messageSendDetailContentId, cancellationToken);
                await SaveOutBoxContentCreatedEvent(messageSendDetailContentId);

                index++;
            }

            return ApplicationResult<Empty>.Success();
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
        private ApplicationResult<Empty> ValidateMessageSendDetailCollection(MessageSendDetailCollection collection)
        {
            string errMsg = String.Empty;
            if (string.IsNullOrEmpty(collection.Email))
                errMsg += "Could not be found email";

            if (string.IsNullOrEmpty(collection.CellPhone))
                errMsg += "Could not be found phone number";

            if (collection.AttributeMappings == null || collection.AttributeMappings.Count == 0)
                errMsg += "Could not be found attributes";

            if (!string.IsNullOrEmpty(errMsg))
                return ApplicationResult<Empty>.Fail(errMsg);

            return ApplicationResult<Empty>.Success();
        }
        private async Task SetErrMsgMessageSendDetail(MessageSendDetailCollection collection, int statusId, CancellationToken cancellation)
        {
            try
            {               
                var messageSendDetailRepo = _unitOfWork.GetRepositoryAsync<MessageSendDetail>();
                var entity = new MessageSendDetail()
                {
                    MessageSendId = collection.MessageSendId,
                    MessageSendDetailStatusId = statusId,
                    FirstName = collection.FirstName,
                    LastName = collection.LastName,
                    CellPhone = collection.CellPhone,
                    Email = collection.Email,
                    ErrorMessage = collection.ErrorMsg,
                };

                await messageSendDetailRepo.AddAsync(entity, cancellation);
                await _unitOfWork.SaveChangesAsync(cancellation);
            }
            catch
            {
            }
        }
        private async Task<ApplicationResult<int>> SaveTransactionalMessageSendDetail(MessageSendDetailCollection collection, string mailContent, string smsContent, string attachPath, int statusId, string verificationCode, CancellationToken cancellation)
        {
            int sendDetailContentId = 0;
            try
            {
                await _unitOfWork.StartTransaction(cancellation);

                await UpdateMessageSendDetail(collection, statusId, verificationCode, cancellation);
                sendDetailContentId = await AddMessageSendDetailContent(collection.MessageSendDetailId, mailContent, smsContent, attachPath, cancellation);

                await _unitOfWork.CloseTransaction(cancellation);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransaction(cancellation);
                var errMsg = ExceptionHandler.GetErrorMessage(ex);
                return ApplicationResult<int>.Fail(errMsg.Item1);
            }

            return ApplicationResult<int>.Success(sendDetailContentId);
        }
        private async Task UpdateMessageSendDetail(MessageSendDetailCollection collection, int statusId, string verificationCode, CancellationToken cancellation)
        {
            var messageSendDetailRepo = _unitOfWork.GetRepositoryAsync<MessageSendDetail>();
            var entity = await messageSendDetailRepo.SingleAsync(x => x.Id == collection.MessageSendDetailId, disableTracking: false, cancellationToken: cancellation);

            var encryptedCode = verificationCode.Encrypt(EncryptCodes.MailSmsVerification);

            entity.MessageSendDetailStatusId = statusId;
            entity.ErrorMessage = collection.ErrorMsg;
            entity.Password = encryptedCode;

            await messageSendDetailRepo.UpdateAsync(entity, cancellation);
            await _unitOfWork.SaveChangesAsync(cancellation);
        }
        private async Task<int> AddMessageSendDetailContent(int messageSendDetailId, string mailContent, string smsContent, string attachPath, CancellationToken cancellation)
        {
            var contentRepo = _unitOfWork.GetRepositoryAsync<MessageSendDetailContent>();
            var entity = new MessageSendDetailContent()
            {
                MessageSendDetailId = messageSendDetailId,
                Mail = mailContent,
                Sms = smsContent,
                AttachFilePath = attachPath
            };
            await contentRepo.AddAsync(entity, cancellation);
            await _unitOfWork.SaveChangesAsync(cancellation);
            return entity.Id;
        }
        private ApplicationResult<string> GetContent(MessageSendDetailCollection messageSendDetail, Template template)
        {
            var templateType = template.TemplateType;
            if (templateType == null)
                return ApplicationResult<string>.Fail($"Could not be found template type.Template Id : {template.Id}");

            string content = template.Content.Trim();
            foreach (var mapping in messageSendDetail.AttributeMappings)
            {
                string oldStr = $"[{mapping.AttributeId}-{mapping.AttributeName}]";
                string newStr = mapping.AttributeValue;
                content = content.Replace(oldStr, newStr);
            }

            return ApplicationResult<string>.Success(content, null);
        }
        private string GetPdfPath(string code, string content)
        {
            string uploadedPath = Path.Combine(_hostingEnvironment.ContentRootPath, "MailAtachmentPdf");
            if (!Directory.Exists(uploadedPath))
            {
                Directory.CreateDirectory(uploadedPath);
            }

            string filePath = Path.Combine(uploadedPath, $"ek-{DateTime.UtcNow.Ticks}.pdf");

            PdfDocument document = PdfGenerator.GeneratePdf(content, PdfSharpCore.PageSize.Letter);
            PdfSecuritySettings securitySettings = document.SecuritySettings;
            securitySettings.UserPassword = code;
            securitySettings.OwnerPassword = EncryptCodes.PdfOwnerCode;
            securitySettings.PermitAccessibilityExtractContent = false;
            securitySettings.PermitAnnotations = false;
            securitySettings.PermitAssembleDocument = false;
            securitySettings.PermitExtractContent = false;
            securitySettings.PermitFormsFill = true;
            securitySettings.PermitFullQualityPrint = false;
            securitySettings.PermitModifyDocument = true;
            securitySettings.PermitPrint = false;

            document.Save(filePath);

            return filePath;
        }
        public async Task<int> GetMessageSendStatusId(string systemName, CancellationToken cancellationToken)
        {
            var messageSendSDetailtatusRepo = _unitOfWork.GetRepositoryAsync<MessageSendDetailStatus>();
            var entity = await messageSendSDetailtatusRepo.SingleAsync(x => x.SystemName == systemName, cancellationToken: cancellationToken);
            return entity.Id;
        }
        private async Task<ApplicationResult<List<MessageGroupTemplate>>> GetMessageGroupTemplatesAsync(int messageGroupId, CancellationToken cancellationToken)
        {
            var messageGroupTempRepo = _unitOfWork.GetRepositoryAsync<MessageGroupTemplate>();
            var mgTempList = await messageGroupTempRepo.GetListAsync(x => x.MessageGroupId == messageGroupId, cancellationToken: cancellationToken);
            if (mgTempList == null || mgTempList.Count == 0)
                return ApplicationResult<List<MessageGroupTemplate>>.Fail($"Could not be found templates.Message Group Id :${messageGroupId}");

            return ApplicationResult<List<MessageGroupTemplate>>.Success(mgTempList.ToList());
        }
        private async Task<ApplicationResult<Template>> GetTemplateAsync(int templateId, CancellationToken cancellationToken)
        {
            var tempRepo = _unitOfWork.GetRepositoryAsync<Template>();
            var template = await tempRepo.SingleAsync(x => x.Id == templateId, cancellationToken: cancellationToken, includes: (x => x.TemplateType));
            if (template == null)
                return ApplicationResult<Template>.Fail($"Could not be found template. Template Id : {templateId}");

            return ApplicationResult<Template>.Success(template);
        }

    }
}