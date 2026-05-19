using MailSender.Application.Handlers.Commands.MessageSend.RequestModels;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MediatR;
using static MailSender.Domain.Constants;

namespace MailSender.Application.Handlers.Commands.MessageSend
{
    public class UpdateMessageSendStatusCommandHandler : IRequestHandler<UpdateMessageSendStatusRequest, ApplicationResult<Empty>>
    {
        private readonly ISendService _sendService;
        public UpdateMessageSendStatusCommandHandler(ISendService sendService)
        {
            _sendService = sendService;
        }
        public async Task<ApplicationResult<Empty>> Handle(UpdateMessageSendStatusRequest request, CancellationToken cancellationToken)
        {
            var validationResult = await _sendService.ValidateUpdateMessageSend(request.MessageSendId,request.StatusSystemName,cancellationToken);
            if (!validationResult.Succeeded)
                return validationResult;

            var updateResult = await _sendService.UpdateMessageSendStatus(request.MessageSendId, request.StatusSystemName, cancellationToken);

            if (!updateResult.Succeeded)
                return ApplicationResult<Empty>.Fail(updateResult.UserMessage);

            if (request.StatusSystemName == MessageSendStatusSystemName.Started)
            {
                await _sendService.ReSendPendingMessageSend(request.MessageSendId, cancellationToken);
            }
            
            return ApplicationResult<Empty>.Success();
        }
    }
}
