using MailSender.Application.Interfaces.Schedule;
using MailSender.Application.MessageBroker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MailSender.Application.Services
{
    internal class WorkerService : BackgroundService
    {
        private IServiceScopeFactory _serviceScopeFactory;
        public WorkerService(IServiceScopeFactory serviceScopeFactory)
            => (_serviceScopeFactory) = (serviceScopeFactory);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                var schedule = scope.ServiceProvider.GetService<ISchedule>();
                var outboxProcessor = scope.ServiceProvider.GetService<OutboxProcessor>();
                schedule.SetRecurring(() => outboxProcessor.PendingMessagesAsync(stoppingToken), "0/10 * * * * ?"); // every 10 sec
            }

            await Task.CompletedTask;
        }
    }
}
