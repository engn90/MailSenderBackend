using MailSender.Application.Handlers.Queries.MessageSend.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Queries.MessageSend.RequestModel
{
    public class GetMessageSendListRequest : IRequest<ApplicationResult<MessageSendVM>>
    {

    }
}
