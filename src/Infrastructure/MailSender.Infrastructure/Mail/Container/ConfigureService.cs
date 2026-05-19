using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MailSender.Infrastructure.Mail.Container
{
    public static class ConfigureService
    {
        public static void AddMailConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MailSettings>(configuration.GetSection(nameof(MailSettings)));
            services.AddScoped<Application.Interfaces.Mail.IMailService, MailKitService>();
        }
    }
}
