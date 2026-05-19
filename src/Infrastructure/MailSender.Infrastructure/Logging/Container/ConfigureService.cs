using MailSender.Application.Interfaces.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace MailSender.Infrastructure.Logging.Container
{
    public static class ConfigureService
    {
        public static void AddAppLoging(this IServiceCollection services)
        {
            services.AddTransient(typeof(IAppLogger<>), typeof(LoggerAdapter<>));
        }
    }
}
