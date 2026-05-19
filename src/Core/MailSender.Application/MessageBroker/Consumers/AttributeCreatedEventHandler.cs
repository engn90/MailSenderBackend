using MailSender.Application.Contracts.Models.Events;
using MailSender.Application.Interfaces.MessageBroker;
using Microsoft.Extensions.DependencyInjection;

namespace MailSender.Application.MessageBroker.Consumers
{
    public class AttributeCreatedEventHandler : IEventHandler<AttributeCreatedEvent>
    {

        public AttributeCreatedEventHandler()
        {

        }
        public async Task ExecuteHandleAsync(AttributeCreatedEvent message, IServiceScope scope, CancellationToken cancellationToken = default)
        {
            //var testService = scope.ServiceProvider.GetRequiredService<ITestService>();
            //await testService.DenemeAsync(message, cancellationToken);
        }
    }
}
