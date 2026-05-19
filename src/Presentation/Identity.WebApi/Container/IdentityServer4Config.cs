using Identity.WebApi.Security;
using Identity.WebApi.Services;
using IdentityServer4.EntityFramework.Services;
using IdentityServer4.EntityFramework.Stores;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Identity.WebApi.Container
{
    public static class IdentityServer4Config
    {
        public static void ConfigureIdentityServer4(this IServiceCollection services, IConfiguration config)
        {
            string identityServerConnectionString = config.GetValue<string>("ConnectionStrings:IdentityServerConnectionDbString");
            string migrationsAssembly = typeof(Startup).GetTypeInfo().Assembly.GetName().Name;

            IIdentityServerBuilder builder = services.AddIdentityServer(options =>
            {
                options.IssuerUri = config.GetValue<string>("IdentityServer4:IssuerUrl");
                options.Caching.ClientStoreExpiration = TimeSpan.FromDays(10);
                options.Caching.ResourceStoreExpiration = TimeSpan.FromDays(10);
                options.Caching.CorsExpiration = TimeSpan.FromHours(10);
            }).AddConfigurationStore(option =>
            {
                option.ConfigureDbContext = builder =>
                {
                    builder.UseSqlServer(identityServerConnectionString, sql => sql.MigrationsAssembly(migrationsAssembly));
                };
            }).AddOperationalStore(option =>
            {
                option.ConfigureDbContext = builder =>
                {
                    builder.UseSqlServer(identityServerConnectionString, sql => sql.MigrationsAssembly(migrationsAssembly));
                };

                option.EnableTokenCleanup = true;
                option.TokenCleanupInterval = 3600;
            })
            .AddJwtBearerClientAuthentication()
            .AddInMemoryCaching()
            .AddClientStoreCache<ClientStore>()
            .AddCorsPolicyCache<CorsPolicyService>()
            .AddConfigurationStoreCache()
            .AddResourceStoreCache<ResourceStore>()
            .AddResourceOwnerValidator<ResourceOwnerPasswordValidator>()
            .AddProfileService<ProfileService>();

            string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if (environment == Environments.Production || environment == Environments.Staging)
            {
                //builder.AddSigningCredential(new X509Certificate2(Path.Combine("idsprod.pfx"), config.GetValue<string>("IdentityServer:CertPass")));
            }
            else
            {
                builder.AddDeveloperSigningCredential();
            }
        }
    }
}
