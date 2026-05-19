using Hangfire;
using Hangfire.SqlServer;
using MailSender.Application.Interfaces.Schedule;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace MailSender.Infrastructure.Schedule.Hangfire.Container
{
    public static class ConfigureService
    {
        public static void AddHangfireSchedule(this IServiceCollection services, IConfiguration configuration)
        {
            var options = new SqlServerStorageOptions()
            {
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                QueuePollInterval = TimeSpan.Zero,
                UseRecommendedIsolationLevel = true,
                DisableGlobalLocks = true // Migration to Schema 7 is required

            };

            services.AddHangfire(x => x.UseSqlServerStorage(configuration.GetValue<string>("ConnectionStrings:HangfireScheduleConnectionDbString"),options ));
            services.AddHangfireServer();
            services.AddSingleton<ISchedule, HangfireSchedule>();
        }
    }
}
