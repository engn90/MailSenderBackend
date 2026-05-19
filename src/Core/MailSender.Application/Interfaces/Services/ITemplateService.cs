using MailSender.Application.Handlers.Commands.Template.RequestModel;
using MailSender.Application.Models.Common;

namespace MailSender.Application.Interfaces.Services
{
    public interface ITemplateService
    {
        Task<ApplicationResult<Empty>> AddTemplateAsync(SaveTemplateCommandRequest request, CancellationToken cancellationToken);
        Task<ApplicationResult<Empty>> UpdateTemplateAsync(SaveTemplateCommandRequest request, CancellationToken cancellationToken);
    }
}
