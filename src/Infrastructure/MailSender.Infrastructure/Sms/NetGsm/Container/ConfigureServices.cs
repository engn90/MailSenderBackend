using MailSender.Application.Interfaces.SMS;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using static MailSender.Application.Models.Common.Constants;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace MailSender.Infrastructure.Sms.NetGsm.Container
{
    public static class ConfigureServices
    {
        public static void AddNetGsmSms(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<NetGsmSettings>(configuration.GetSection(nameof(NetGsmSettings)));
            services.AddScoped<ISmsService, NetGsmSmsService>();
            services.AddHttpClient(SmsIntegrationName.NETGSM, (client) =>
            {
                client.BaseAddress = new Uri(configuration.GetValue<string>("NetGsmSettings:RequestUrl"));
            });
        }
    }
}
