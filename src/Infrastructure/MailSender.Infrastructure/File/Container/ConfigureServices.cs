using MailSender.Application.Interfaces.File;
using Microsoft.Extensions.DependencyInjection;

namespace MailSender.Infrastructure.File.Container
{
    public static class ConfigureServices
    {
        public static void AddFileSerivces(this IServiceCollection services)
        {
            services.AddScoped<ICsvProcess,CsvHelperProcess>();
        }
    }
}
