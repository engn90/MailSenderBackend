
using MailSender.Application.Handlers.Queries.Template.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Queries.Template.RequestModel
{
    public class GetTemplateListRequest: IRequest<ApplicationResult<GetTemplateListVM>>
    {
    }
}
