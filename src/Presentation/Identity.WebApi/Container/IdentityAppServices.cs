using Identity.WebApi.Interfaces;
using Identity.WebApi.Services;

namespace Identity.WebApi.Container
{
    public static class IdentityAppServices
    {
        public static IServiceCollection AddIdentityAppServices(this IServiceCollection services)
        {
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IUserService, UserService>();
            return services;
        }

    }
}
