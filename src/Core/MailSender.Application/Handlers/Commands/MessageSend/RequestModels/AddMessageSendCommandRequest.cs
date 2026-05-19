using FluentValidation;
using MailSender.Application.Handlers.Commands.MessageSend.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.MessageSend.RequestModels
{
    [DataContract]
    public class AddMessageSendCommandRequest : IRequest<ApplicationResult<AddMessageSendVM>>
    {
        [DataMember(Name = "messageGroupId")]
        public int MessageGroupId { get; set; }

        [DataMember(Name = "filePath")]
        public string FilePath { get; set; }
    }

    public class AddMessageSendCommandRequestValidator : AbstractValidator<AddMessageSendCommandRequest>
    {
        public AddMessageSendCommandRequestValidator()
        {
            RuleFor(x => x.MessageGroupId).GreaterThan(default(int));
            RuleFor(x => x.FilePath).NotEmpty();
        }
    }
}
