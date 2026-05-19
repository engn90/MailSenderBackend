using MailSender.Application.Handlers.Commands.MessageSend.RequestModels;
using MailSender.Application.Interfaces.Schedule;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MediatR;
using static MailSender.Domain.Constants;

namespace MailSender.Application.Handlers.Commands.MessageSend
{
    public class MessageSendSetScheduleAsync : IRequestHandler<MessageSendSetScheduleRequest, ApplicationResult<Empty>>
    {
        private readonly ISendService _sendService;
        private readonly ISchedule _schedule;
        private readonly IMessageService _messageService;

        public MessageSendSetScheduleAsync(ISendService sendService, ISchedule schedule, IMessageService messageService)
        {
            _sendService = sendService;
            _schedule = schedule;
            _messageService = messageService;
        }
        public async Task<ApplicationResult<Empty>> Handle(MessageSendSetScheduleRequest request, CancellationToken cancellationToken)
        {
            if (request.ScheduleType == ScheduleType.Delay && !request.ScheduleDate.HasValue)
                return ApplicationResult<Empty>.Fail("Please selecte a schedule date");


            if (request.ScheduleType == ScheduleType.Now)
            {
                var updStatus = await _messageService.UpdateMessageSendStatus(request.MessageSendId, MessageSendStatusSystemName.Waiting, cancellationToken);
                var result = await _sendService.SendMessageSendStartedEvent(request.MessageSendId, cancellationToken);
                return result;
            }

            var updResult = await _messageService.UpdateMessageSendStatus(request.MessageSendId, MessageSendStatusSystemName.Scheduled, cancellationToken);
            if (!updResult.Succeeded)
                return ApplicationResult<Empty>.Fail(updResult.UserMessage);
            
            var difDate = request.ScheduleDate.Value - DateTime.UtcNow;
            _schedule.SetDelayedJob(() => _sendService.UploadMessageSendDataToNoSql(request.MessageSendId, cancellationToken), difDate);
            return ApplicationResult<Empty>.Success();
        }
    }
}
