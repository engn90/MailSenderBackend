using Microsoft.EntityFrameworkCore;

namespace MailSender.Persistence.EntityFrameworkCore.Seed
{
    public class DbContextSeed<TContext> where TContext : DbContext
    {
        public static void Seed(TContext context, int retry = 0)
        {
            var retryForAvailability = retry;
            try
            {
                if (context.Database.IsSqlServer())
                {
                    context.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
                if (retryForAvailability >= 10) throw;

                retryForAvailability++;
                Seed(context, retryForAvailability);
                throw;
            }
        }
    }
}
