using MailSender.Application.Handlers.Commands.MessageGroup.RequestModel;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Commands.MessageGroup
{
    public class SaveMessageGroupCommandHandler : IRequestHandler<SaveMessageGroupCommandRequest, ApplicationResult<Empty>>
    {
        private readonly IMessageService _messageService;
        public SaveMessageGroupCommandHandler(IMessageService messageService)
        {
            _messageService = messageService;
        }
        public async Task<ApplicationResult<Empty>> Handle(SaveMessageGroupCommandRequest request, CancellationToken cancellationToken)
        {
            if (request.Id > 0)
                return await _messageService.UpdateMessageGroupAsync(request, cancellationToken);

            return await _messageService.AddMessageGroupAsync(request, cancellationToken);
        }
    }
}
