using MailSender.Application.Contracts.Interfaces;

namespace MailSender.Application.Interfaces.MessageBroker
{
    public interface IEventBus
    {
        Task SendAsync<TCommand>(TCommand message, CancellationToken cancellationToken = default) where TCommand : ICommand;
        Task PublishAsync<TEvent>(TEvent message, CancellationToken cancellationToken = default) where TEvent : IEvent;
    }
}
