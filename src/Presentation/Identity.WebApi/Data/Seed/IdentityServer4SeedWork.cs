using Identity.WebApi.Models.Configs;
using IdentityServer4.EntityFramework.DbContexts;
using IdentityServer4.EntityFramework.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Identity.WebApi.Data.Seed
{
    public class IdentityServer4SeedWork
    {
        public static void Seed(ConfigurationDbContext context, IConfiguration configuration)
        {
            if (context.Database.IsSqlServer())
            {
                context.Database.Migrate();
                foreach (IdentityServer4.Models.Client client in IdentityServer4Config.Clients(configuration))
                {
                    if (!context.Clients.Any(x => x.ClientId == client.ClientId))
                    {
                        context.Clients.Add(client.ToEntity());
                    }
                }

                foreach (IdentityServer4.Models.ApiResource resource in IdentityServer4Config.ApiResources)
                {
                    if (!context.ApiResources.Any(x => x.Name == resource.Name))
                    {
                        context.ApiResources.Add(resource.ToEntity());
                    }
                }

                foreach (IdentityServer4.Models.ApiScope scope in IdentityServer4Config.ApiScopes)
                {
                    if (!context.ApiScopes.Any(x => x.Name == scope.Name))
                    {
                        context.ApiScopes.Add(scope.ToEntity());
                    }
                }

                foreach (IdentityServer4.Models.IdentityResource resource in IdentityServer4Config.IdentityResources)
                {
                    if (!context.IdentityResources.Any(x => x.Name == resource.Name))
                    {
                        context.IdentityResources.Add(resource.ToEntity());
                    }
                }

                context.SaveChanges();
            }
        }
    }
}
