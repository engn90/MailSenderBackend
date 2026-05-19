using MailSender.Application.Extensions;
using MailSender.Application.Interfaces.Models;
using Microsoft.AspNetCore.Http;
using System.Text;

namespace MailSender.Application.Middleware
{
    public  class IdentityUserInfoMiddleware
    {
        private readonly RequestDelegate _next;
        public IdentityUserInfoMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext httpContext, IIdentityUser identityUser)
        {
            try
            {
                var authHeader = httpContext.GetHeader("Authorization");
                if (authHeader != null && authHeader.StartsWith("Bearer"))
                {
                    identityUser.UserId = httpContext.GetUserId();
                    identityUser.FirstName = Encoding.UTF8.GetString(Convert.FromBase64String(httpContext.GetClaimValue(nameof(identityUser.FirstName))));
                    identityUser.LastName = Encoding.UTF8.GetString(Convert.FromBase64String(httpContext.GetClaimValue(nameof(identityUser.LastName))));
                    identityUser.TenantId = Convert.ToInt32(httpContext.GetClaimValue("TenantId"));
                    identityUser.TenantName = httpContext.GetClaimValue("TenantName");
                    identityUser.TenantApplicationId = Convert.ToInt32(httpContext.GetClaimValue("TenantApplicationId"));
                    identityUser.UserApplicationId = Convert.ToInt32(httpContext.GetClaimValue("UserApplicationId"));
                    identityUser.RoleIds = httpContext.GetClaimValue("RoleIds").Split(",").Select(r => Convert.ToInt32(r)).ToArray();
                }
            }
            catch
            {

            }
            await _next(httpContext);
        }
    }
}
