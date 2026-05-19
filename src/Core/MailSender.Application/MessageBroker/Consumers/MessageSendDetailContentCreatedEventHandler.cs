using MailSender.Application.Contracts.Models.Events;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Interfaces.MessageBroker;
using MailSender.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MailSender.Application.MessageBroker.Consumers
{
    public class MessageSendDetailContentCreatedEventHandler : IEventHandler<MessageSendDetailContentCreatedEvent>
    {
        public async Task ExecuteHandleAsync(MessageSendDetailContentCreatedEvent message, IServiceScope scope, CancellationToken cancellationToken = default)
        {
            var logger = scope.ServiceProvider.GetRequiredService<IAppLogger<MessageSendDetailContentCreatedEventHandler>>();
            var mailSendService = scope.ServiceProvider.GetRequiredService<IMailSendService>();
            var messageService = scope.ServiceProvider.GetRequiredService<IMessageService>();
            var result = await mailSendService.SendEmailAsync(message.MessageSendDetailContentId, cancellationToken);
            if (result.Succeeded)
                logger.LogInformation($"MessageSendDetailContentCreatedEventHandler completed succesfully.MessageSendDetailContentId : {message.MessageSendDetailContentId}");
            else if (!string.IsNullOrEmpty(result.UserMessage))
                logger.LogError(result.UserMessage);
        }
    }
}
