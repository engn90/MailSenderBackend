using Hangfire;
using Microsoft.AspNetCore.Builder;

namespace MailSender.Infrastructure.Schedule.Hangfire.Container
{
    public static class AppBuilder
    {
        public static IApplicationBuilder UseHangfireScheduleDashboard(this IApplicationBuilder app)
        {
            app.UseHangfireDashboard();
            return app;
        }
    }
}
