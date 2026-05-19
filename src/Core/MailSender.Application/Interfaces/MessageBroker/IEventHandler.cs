using Microsoft.Extensions.DependencyInjection;

namespace MailSender.Application.Interfaces.MessageBroker
{
    public interface IEventHandler<T> where T : class
    {
        public Task ExecuteHandleAsync(T message,IServiceScope scope, CancellationToken cancellationToken = default);
    }
}
