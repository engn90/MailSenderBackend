using MailSender.Application.Handlers.Queries.Attribute.ViewModels;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Queries.Attribute.RequestModels
{
    public class GetAttributeListRequest : IRequest<ApplicationResult<GetAttributeListVm>>
    {
    }
}
