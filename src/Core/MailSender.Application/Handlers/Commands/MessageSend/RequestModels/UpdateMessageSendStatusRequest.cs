using FluentValidation;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.MessageSend.RequestModels
{
    [DataContract]
    public class UpdateMessageSendStatusRequest: IRequest<ApplicationResult<Empty>>
    {
        [DataMember(Name = "messageSendId")]
        public int MessageSendId { get; set; }

        [DataMember(Name = "statusSystemName")]
        public string StatusSystemName { get; set; }
    }

    public class UpdateMessageSendStatusRequestValidator: AbstractValidator<UpdateMessageSendStatusRequest>
    {
        public UpdateMessageSendStatusRequestValidator()
        {
            RuleFor(x => x.MessageSendId).GreaterThan(default(int));
            RuleFor(x => x.StatusSystemName).NotEmpty();
        }
    }
}
