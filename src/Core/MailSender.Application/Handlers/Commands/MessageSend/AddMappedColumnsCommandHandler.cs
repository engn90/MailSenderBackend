using MailSender.Application.Handlers.Commands.MessageSend.RequestModels;
using MailSender.Application.Handlers.Commands.MessageSend.ViewModel;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Commands.MessageSend
{
    public class AddMappedColumnsCommandHandler : IRequestHandler<AddMappedColumnsCommandRequest, ApplicationResult<AddMappedColumnsVM>>
    {
        private readonly IMessageService _messageService;
        public AddMappedColumnsCommandHandler(IMessageService messageService)
        {
            _messageService = messageService;
        }
        public async Task<ApplicationResult<AddMappedColumnsVM>> Handle(AddMappedColumnsCommandRequest request, CancellationToken cancellationToken)
        {
            var addedResult = await _messageService.AddMappedColumns(request, cancellationToken);
            if (!addedResult.Succeeded)
                return ApplicationResult<AddMappedColumnsVM>.Fail(addedResult.UserMessage);

            var result = await _messageService.GetMappedColumnVM(request, addedResult.Data, cancellationToken);
            return result;
        }
    }
}
