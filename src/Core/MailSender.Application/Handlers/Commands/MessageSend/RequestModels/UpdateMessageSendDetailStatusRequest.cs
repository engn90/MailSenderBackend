using FluentValidation;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.MessageSend.RequestModels
{
    [DataContract]
    public class UpdateMessageSendDetailStatusRequest : IRequest<ApplicationResult<Empty>>
    {
        [DataMember(Name = "messageSendId")]
        public int MessageSendId { get; set; }

        [DataMember(Name = "messageSendDetailId")]
        public int MessageSendDetailId { get; set; }

        [DataMember(Name = "statusSystemName")]
        public string StatusSystemName { get; set; }
    }

    public class UpdateMessageSendDetailStatusRequestValidator : AbstractValidator<UpdateMessageSendDetailStatusRequest>
    {
        public UpdateMessageSendDetailStatusRequestValidator()
        {
            RuleFor(x => x.MessageSendId).GreaterThan(default(int));
            RuleFor(x => x.MessageSendDetailId).GreaterThan(default(int));
            RuleFor(x => x.StatusSystemName).NotEmpty();
        }
    }
}
