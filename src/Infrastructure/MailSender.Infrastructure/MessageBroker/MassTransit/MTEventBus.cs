using MailSender.Application.Contracts.Interfaces;
using MailSender.Application.Interfaces.MessageBroker;
using MassTransit;

namespace MailSender.Infrastructure.MessageBroker.MassTransit
{
    public class MTEventBus : IEventBus
    {
        private readonly IBus _bus;
        public MTEventBus(IBus bus)
        {
            _bus = bus;
        }
        public async Task PublishAsync<TEvent>(TEvent message, CancellationToken cancellationToken = default) where TEvent : IEvent
        {
           await _bus.Publish(message, cancellationToken); 
        }

        public async Task SendAsync<TCommand>(TCommand message, CancellationToken cancellationToken = default) where TCommand : ICommand
        {
            await _bus.Send(message, cancellationToken);
        }
    }
}
