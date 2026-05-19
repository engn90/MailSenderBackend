using Identity.WebApi.Data.Seed;
using IdentityServer4.EntityFramework.DbContexts;
using MailSender.Persistence.EntityFrameworkCore.Contexts;
using MailSender.Persistence.EntityFrameworkCore.Seed;

namespace Identity.WebApi.Container
{
    public static class ServiceProviderExtensions
    {
        public static void IdentityServeMigrateAndSeed(this IServiceProvider serviceProvider, IConfiguration configuration)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                IdentityDbContext identityContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
                IdentityContextSeed.Seed(identityContext, configuration);

                ConfigurationDbContext context = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
                IdentityServer4SeedWork.Seed(context, configuration);

                PersistedGrantDbContext contextPersist = scope.ServiceProvider.GetRequiredService<PersistedGrantDbContext>();
                PersistedGrantSeedWork.Seed(contextPersist);
            }
        }
    }
}
