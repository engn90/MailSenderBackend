using MailSender.Application.Contracts.Models.Events;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Interfaces.MessageBroker;
using MailSender.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using static MailSender.Domain.Constants;

namespace MailSender.Application.MessageBroker.Consumers
{
    public class MessageSendUploadedEventHandler : IEventHandler<MessageSendUploadedEvent>
    {

        public async Task ExecuteHandleAsync(MessageSendUploadedEvent message, IServiceScope scope, CancellationToken cancellationToken = default)
        {
            var contentService = scope.ServiceProvider.GetRequiredService<IContentService>();
            var logger = scope.ServiceProvider.GetRequiredService<IAppLogger<MessageSendUploadedEventHandler>>();
            var messageService = scope.ServiceProvider.GetRequiredService<IMessageService>();

            try
            {
                var result = await contentService.GenerateContents(message.MessageSendId, cancellationToken);
                if (result.Succeeded)
                    logger.LogInformation($"MessageSendUploadedEventHandler completed succesfully.Message Send Id : {message.MessageSendId}");
                else if (!string.IsNullOrEmpty(result.UserMessage))
                    logger.LogError(result.UserMessage);

            }
            catch (Exception ex)
            {
                string errMsg = $"Unhandled error occured while processing {nameof(MessageSendUploadedEventHandler)}.Error : {ex.Message}";
                await messageService.UpdateMessageSendStatus(message.MessageSendId, MessageSendStatusSystemName.Failed, cancellationToken, errMsg: errMsg);
                logger.LogError(ex, $"Error occured while processing {nameof(MessageSendUploadedEventHandler)}");
            }
        }
    }
}
