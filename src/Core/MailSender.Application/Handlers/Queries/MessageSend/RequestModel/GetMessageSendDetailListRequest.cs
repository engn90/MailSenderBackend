using FluentValidation;
using MailSender.Application.Handlers.Queries.MessageSend.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Queries.MessageSend.RequestModel
{
    [DataContract]
    public class GetMessageSendDetailListRequest : IRequest<ApplicationResult<List<GetMessageSendDetailVM>>>
    {
        [DataMember(Name = "messageSendId")]
        public int MessageSendId { get; set; }
    }

    public class GetMessageSendDetailListRequestValidator : AbstractValidator<GetMessageSendDetailListRequest>
    {
        public GetMessageSendDetailListRequestValidator()
        {
            RuleFor(x => x.MessageSendId).GreaterThan(default(int));
        }
    }
}
