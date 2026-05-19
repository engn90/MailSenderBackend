using FluentValidation;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;
using static MailSender.Domain.Constants;

namespace MailSender.Application.Handlers.Commands.MessageSend.RequestModels
{
    [DataContract]
    public class MessageSendSetScheduleRequest: IRequest<ApplicationResult<Empty>>
    {
        [DataMember(Name = "messageSendId")]
        public int MessageSendId { get; set; }

        [DataMember(Name = "scheduleType")]
        public ScheduleType ScheduleType { get; set; }

        [DataMember(Name = "scheduleDate")]
        public DateTime? ScheduleDate { get; set; }

    }

    public class MessageSendSetScheduleRequestValidator : AbstractValidator<MessageSendSetScheduleRequest>
    {
        public MessageSendSetScheduleRequestValidator()
        {
            RuleFor(x => x.MessageSendId).GreaterThan(default(int));
            RuleFor(x => x.ScheduleType).IsInEnum().NotNull();
        }
    }
}
