using MailSender.Application.Interfaces.MessageBroker;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace MailSender.Infrastructure.MessageBroker.MassTransit.Consumer
{
    public class MTGenericConsumer<THandler, TMessage> : IConsumer<TMessage>
        where TMessage : class
        where THandler : IEventHandler<TMessage>
    {
        private readonly THandler _handler;
        private IServiceScopeFactory _serviceScopeFactory;
        public MTGenericConsumer(IServiceScopeFactory serviceScopeFactory)
        {
            object instance = Activator.CreateInstance(typeof(THandler));
            _handler = (THandler)instance;
            _serviceScopeFactory = serviceScopeFactory;
        }
        public async Task Consume(ConsumeContext<TMessage> context)
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                await _handler.ExecuteHandleAsync(context.Message, scope);
            } 
        }
    }
}
