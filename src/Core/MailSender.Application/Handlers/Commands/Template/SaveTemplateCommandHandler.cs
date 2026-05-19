using MailSender.Application.Handlers.Commands.Template.RequestModel;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Commands.Template
{
    public class SaveTemplateCommandHandler : IRequestHandler<SaveTemplateCommandRequest, ApplicationResult<Empty>>
    {
        private readonly ITemplateService _templateService;
        public SaveTemplateCommandHandler(ITemplateService templateService)
        {
            _templateService = templateService;
        }
        public async Task<ApplicationResult<Empty>> Handle(SaveTemplateCommandRequest request, CancellationToken cancellationToken)
        {
            if (request.Id > 0)
                return await _templateService.UpdateTemplateAsync(request, cancellationToken);

            return await _templateService.AddTemplateAsync(request, cancellationToken);
        }
    }
}
