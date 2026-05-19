using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.DataAccess.Contexts;
using MailSender.Persistence.EntityFrameworkCore.Contexts;
using MailSender.Persistence.EntityFrameworkCore.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MailSender.Persistence.EntityFrameworkCore.Container
{
    public static class ConfigureServices
    {
        public static void AddEFUnitOfWork<TContext>(this IServiceCollection services, string connectionString) where TContext : DbContext
        {
            if (string.IsNullOrEmpty(connectionString)) throw new ArgumentNullException(nameof(connectionString));

            services.AddDbContext<TContext>(options => options.UseSqlServer(connectionString));
            services.AddScoped<IUnitOfWork, EFUnitOfWork<TContext>>();
        }

        public static IServiceCollection AddEFUnitOfWork<TContext1, TContext2, TContext2Type>(this IServiceCollection services, string context1ConnectionString, string context2ConnectionString)
            where TContext1 : DbContext
            where TContext2 : DbContext
            where TContext2Type : IDbContext
        {
            if (string.IsNullOrEmpty(context1ConnectionString)) throw new ArgumentNullException(nameof(context1ConnectionString));
            if (string.IsNullOrEmpty(context2ConnectionString)) throw new ArgumentNullException(nameof(context2ConnectionString));

            services.AddDbContext<TContext1>(options => options.UseSqlServer(context1ConnectionString));
            services.AddScoped<IUnitOfWork, EFUnitOfWork<TContext1>>();

            services.AddDbContext<TContext2>(options => options.UseSqlServer(context2ConnectionString));
            services.AddScoped<IUnitOfWork<TContext2Type>, EFUnitOfWork<TContext2, TContext2Type>>();
            return services;
        }
        public static IServiceCollection AddIdentityContext(this IServiceCollection services)
        {
            services.AddScoped<IIdentityDbContext,IdentityDbContext>();
            return services;
        }
        public static void MigrateAndSeed<TContext>(this IServiceProvider serviceProvider) where TContext : DbContext
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var scopedProvider = scope.ServiceProvider;
                var dbContext = scopedProvider.GetRequiredService<TContext>();
                DbContextSeed<TContext>.Seed(dbContext);
            }
        }
        public static void MailSenderMigrateAndSeed(this IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var scopedProvider = scope.ServiceProvider;
                var mailSenderContext = scopedProvider.GetRequiredService<EFMailSenderDbContext>();
                MailSenderContextSeed.Seed(mailSenderContext);
            }
        }
    }
}
