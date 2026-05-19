using Identity.WebApi.Interfaces;
using Identity.WebApi.Models.Configs;
using Identity.WebApi.Services;

namespace Identity.WebApi.Container
{
    public static class LdapServiceConfig
    {
        public static void AddLdapService(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<LdapConfigs>(configuration.GetSection(nameof(LdapConfigs)));
            services.AddTransient<ILdapService, LdapService>();
        }
    }
}
