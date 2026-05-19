using MailSender.Application.Handlers.Commands.MessageSend.RequestModels;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MediatR;
using static MailSender.Domain.Constants;

namespace MailSender.Application.Handlers.Commands.MessageSend
{
    public class UpdateMessageSendDetailStatusCommandHandler : IRequestHandler<UpdateMessageSendDetailStatusRequest, ApplicationResult<Empty>>
    {
        private readonly ISendService _sendService;
        public UpdateMessageSendDetailStatusCommandHandler(ISendService sendService)
        {
            _sendService = sendService;
        }
        public async Task<ApplicationResult<Empty>> Handle(UpdateMessageSendDetailStatusRequest request, CancellationToken cancellationToken)
        {
            var validationResult = await _sendService.ValidateUpdateMessageSendDetail(request.MessageSendId,request.MessageSendDetailId,request.StatusSystemName,cancellationToken);
            if (!validationResult.Succeeded)
                return validationResult;

            if (request.StatusSystemName != MessageSendDetailStatusSystemName.Start)
            {
                var result = await _sendService.UpdateMessageSendDetailStatus(request.MessageSendId, request.MessageSendDetailId, request.StatusSystemName, cancellationToken);
                return result;
            }

            var resultResentd = await _sendService.ReSendPendingMessageSendDetail(request.MessageSendId, request.MessageSendDetailId, cancellationToken);
            return resultResentd;
        }
    }
}
