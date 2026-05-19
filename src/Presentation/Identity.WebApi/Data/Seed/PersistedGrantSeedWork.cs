using IdentityServer4.EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Identity.WebApi.Data.Seed
{
    public class PersistedGrantSeedWork
    {
        public static void Seed(PersistedGrantDbContext context)
        {
            if (context.Database.IsSqlServer())
            { 
                context.Database.Migrate();
            }
        }
    }
}
