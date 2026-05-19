using MailSender.Application.Handlers.Queries.MessageGroup.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Queries.MessageGroup.RequestModel
{
    public class GetMessageGroupListRequest: IRequest<ApplicationResult<List<MessageGroupVM>>>
    {
    }
}
