using MailSender.Persistence.EntityFrameworkCore.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using static MailSender.Domain.Constants;

namespace MailSender.Persistence.EntityFrameworkCore.Seed
{
    public class IdentityContextSeed
    {
        public static void Seed(IdentityDbContext context, IConfiguration configuration)
        {
            if (context.Database.IsSqlServer())
            {
                context.Database.Migrate();
                
                foreach (var item in IdentityInitialData.Roles(configuration))
                {
                    if (!context.Roles.Any(x => x.Name == item.Name))
                        context.Roles.Add(item);
                }

                foreach (var status in IdentityInitialData.UserStatusTypes())
                {
                    if (!context.UserStatusTypes.Any(x => x.Name == status.Name))
                        context.UserStatusTypes.Add(status);
                }

                foreach (var item in IdentityInitialData.Claims())
                {
                    if (!context.Claims.Any(x => x.Name == item.Name))
                    {
                        context.Claims.Add(item);
                        context.SaveChanges();
                        context.RoleClaims.Add(new Domain.Entities.Identity.RoleClaim()
                        {
                            RoleId = (int)Role.Admin,
                            ClaimId = item.Id
                        });
                    }
                }
                context.SaveChanges();
            }
        }
    }
}
