using MailSender.Application.Hubs;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Interfaces.Mail;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Interfaces.SMS;
using MailSender.Application.Models.Common;
using MailSender.Application.Models.Mail;
using MailSender.Application.Models.Sms;
using MailSender.Domain.Entities.MailSender;
using Microsoft.AspNetCore.SignalR;
using static MailSender.Domain.Constants;

namespace MailSender.Application.Services
{
    public class MailSendService : IMailSendService
    {
        private readonly IAppLogger<MailSendService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly INoSqlService _noSqlService;
        private readonly IMailService _mailService;
        private readonly IMessageService _messageService;
        private readonly ISmsService _smsService;
        private readonly IHubContext<MessageSendHub, IMessageSendHub> _hubContext;
        public MailSendService(IAppLogger<MailSendService> logger, IUnitOfWork unitOfWork, INoSqlService noSqlService, IMailService mailService, IMessageService messageService, ISmsService smsService, IHubContext<MessageSendHub, IMessageSendHub> hubContext)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _noSqlService = noSqlService;
            _mailService = mailService;
            _messageService = messageService;
            _smsService = smsService;
            _hubContext = hubContext;
        }

        public async Task<ApplicationResult<Empty>> SendEmailAsync(int messageSendDetailContentId, CancellationToken cancellationToken)
        {
            var contentEntityResult = await GetContentEntityAsync(messageSendDetailContentId, cancellationToken);
            if (!contentEntityResult.Succeeded)
                return ApplicationResult<Empty>.Fail(contentEntityResult.UserMessage);

            var contentEntity = contentEntityResult.Data;
            var messageSendDetail = contentEntity.MessageSendDetail;
           
                bool isValidMessageSend = await _noSqlService.CheckMessageSend(messageSendDetail.MessageSendId, MessageSendStatusSystemName.Started, cancellationToken);
                if (!isValidMessageSend)
                    return ApplicationResult<Empty>.Success();

                string findStatus = MessageSendDetailStatusSystemName.Generated;
                string updateStatus = MessageSendDetailStatusSystemName.Sending;

                var getDetailCollectionResult = await _noSqlService
                        .FindAndModifyStatusMessageSendDetailCollection(messageSendDetail.MessageSendId, messageSendDetailContentId,findStatus, updateStatus, cancellationToken);

                if (!getDetailCollectionResult.Succeeded)
                    return ApplicationResult<Empty>.Fail(getDetailCollectionResult.UserMessage);

                var collection = getDetailCollectionResult.Data;
                await _hubContext.Clients.All.MessageSendDetailStatusUpdated(new Models.Hub.MessageSendDetailStatusHub(collection.MessageSendDetailId, MessageSendDetailStatusSystemName.Sending));

            try
            {
                SendSmsRequest smsRequest = new SendSmsRequest
                {
                    SmsBody = contentEntity.Sms,
                    SmsHeader = "Verification",
                    ToGsmNo = messageSendDetail.CellPhone
                };

                //var smsRespone = await _smsService.SendSMSAsync(smsRequest, cancellationToken);
                //if (!smsRespone.IsSucceed)
                //{
                //    string errMsg = $"Sms gönderim hatası:{smsRespone.ErrorMessage}";
                //    await _noSqlService.SetErrMsgToMessageSendDetailCollection(messageSendDetail.MessageSendId, collection.MessageSendDetailId, errMsg, cancellationToken);
                //    var updDetailResult = await _messageService.UpdateMessageSendDetailStatusAsync(messageSendDetail.Id, MessageSendDetailStatusSystemName.Failed, cancellationToken, errMsg);
                //    await _messageService.CheckMessageSendIsCompleted(messageSendDetail.MessageSendId, cancellationToken);
                //    return ApplicationResult<Empty>.Fail(errMsg);
                //}

                var mailReq = GetMailRequest(contentEntity, messageSendDetail);
                var mailSendResult = await _mailService.SendAsync(mailReq, cancellationToken);
                if (!mailSendResult.IsSucceed)
                {
                    string errMsg = $"Mail gönderim hatası:{mailSendResult.ErrorMessage}";
                    await _noSqlService.SetErrMsgToMessageSendDetailCollection(messageSendDetail.MessageSendId, collection.MessageSendDetailId, errMsg, cancellationToken);
                    var updDetailResult = await _messageService.UpdateMessageSendDetailStatusAsync(messageSendDetail.Id, MessageSendDetailStatusSystemName.Failed, cancellationToken, errMsg);
                    await _messageService.CheckMessageSendIsCompleted(messageSendDetail.MessageSendId, cancellationToken);
                    return ApplicationResult<Empty>.Fail(errMsg);
                }


                await _noSqlService.SetStatusToMessageSendDetailCollection(messageSendDetail.MessageSendId, collection.MessageSendDetailId, MessageSendDetailStatusSystemName.Completed, cancellationToken);
                await _messageService.UpdateMessageSendDetailStatusAsync(messageSendDetail.Id, MessageSendDetailStatusSystemName.Completed, cancellationToken);
                await _hubContext.Clients.All.MessageSendDetailStatusUpdated(new Models.Hub.MessageSendDetailStatusHub(collection.MessageSendDetailId, MessageSendDetailStatusSystemName.Completed));
                await _messageService.CheckMessageSendIsCompleted(messageSendDetail.MessageSendId, cancellationToken);


                return ApplicationResult<Empty>.Success();
            }
            catch (Exception ex)
            {
                string errMsg = $"Unhandled error occured while send mail. Error : {ex.Message}";
                await _noSqlService.SetErrMsgToMessageSendDetailCollection(messageSendDetail.MessageSendId, collection.MessageSendDetailId, errMsg, cancellationToken);
                var updDetailResult = await _messageService.UpdateMessageSendDetailStatusAsync(messageSendDetail.Id, MessageSendDetailStatusSystemName.Failed, cancellationToken, errMsg);
                return ApplicationResult<Empty>.Fail(errMsg);
            }           
        }
        private MailSendingRequest GetMailRequest(MessageSendDetailContent content, MessageSendDetail messageSendDetail)
        {
            MailSendingRequest request = new MailSendingRequest();

            request.ToList = new List<string>();
            request.ToList.Add(messageSendDetail.Email);

            request.AttachmentPath = new List<string>();
            request.AttachmentPath.Add(content.AttachFilePath);
            request.Body = content.Mail;
            return request;
        }
        private async Task<ApplicationResult<MessageSendDetailContent>> GetContentEntityAsync(int messageSendDetailContentId, CancellationToken cancellationToken)
        {
            if (messageSendDetailContentId == 0)
                return ApplicationResult<MessageSendDetailContent>.Fail("MessageSendDetailContentId must be greater then 0");

            var repo = _unitOfWork.GetRepositoryAsync<MessageSendDetailContent>();
            var entity = await repo.SingleAsync(x => x.Id == messageSendDetailContentId, cancellationToken: cancellationToken, includes: (x => x.MessageSendDetail));
            if (entity == null)
                return ApplicationResult<MessageSendDetailContent>.Fail($"Coquld not be found MessageSendDetailContent. Id : {messageSendDetailContentId}");

            return ApplicationResult<MessageSendDetailContent>.Success(entity);
        }
    }
}
