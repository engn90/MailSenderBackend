using MailSender.Application.Interfaces.MessageBroker;
using MailSender.Application.Contracts.Models.Events;
using Microsoft.Extensions.DependencyInjection;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Interfaces.Logging;
using static MailSender.Domain.Constants;

namespace MailSender.Application.MessageBroker.Consumers
{
    public class MessageSendStartedEventHandler : IEventHandler<MessageSendStartedEvent>
    {
        public async Task ExecuteHandleAsync(MessageSendStartedEvent message, IServiceScope scope, CancellationToken cancellationToken = default)
        {
            var sendService = scope.ServiceProvider.GetRequiredService<ISendService>();
            var logger = scope.ServiceProvider.GetRequiredService<IAppLogger<MessageSendStartedEventHandler>>();
            var messageService = scope.ServiceProvider.GetRequiredService<IMessageService>();
            try
            {

                var uploadResult = await sendService.UploadMessageSendDataToNoSql(message.MessageSendId, cancellationToken);
                if (uploadResult.Succeeded)
                    logger.LogInformation($"MessageSendStartedEventHandler completed succesfully.Message Send Id : {message.MessageSendId}");
                else if (!string.IsNullOrEmpty(uploadResult.UserMessage))
                    logger.LogError(uploadResult.UserMessage);

            }
            catch (Exception ex)
            {
                string errMsg = $"Unhandled error occured while processing {nameof(MessageSendStartedEventHandler)}.Error : {ex.Message}";
                await messageService.UpdateMessageSendStatus(message.MessageSendId, MessageSendStatusSystemName.Failed, cancellationToken, errMsg: errMsg);
                logger.LogError(ex, $"Error occured while processing {nameof(MessageSendStartedEventHandler)}");
            }
        }
    }
}
