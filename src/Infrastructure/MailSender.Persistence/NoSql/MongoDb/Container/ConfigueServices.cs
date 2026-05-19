using MailSender.Application.Interfaces.DataAccess.NoSql;
using MailSender.Persistence.NoSql.MongoDb.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MailSender.Persistence.NoSql.MongoDb.Container
{
    public static class ConfigueServices
    {
        public static void AddMongoDb(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<MongoDbSettings>(configuration.GetSection(nameof(MongoDbSettings)));
            services.AddScoped<INoSqlRepository, MongoRepository>();
        }
    }
}
