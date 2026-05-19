using MailSender.Application.Middleware;
using Microsoft.AspNetCore.Builder;

namespace MailSender.Application.Container
{
    public static class ApplicationBuilders
    {
        public static IApplicationBuilder UseCustomExceptionMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            return app;
        }
        public static IApplicationBuilder UseIdentityUserInfoMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<IdentityUserInfoMiddleware>();
            return app;
        }
    }
}
