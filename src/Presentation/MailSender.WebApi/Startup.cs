using MailSender.Persistence.EntityFrameworkCore.Container;
using MailSender.Application.Container;
using MailSender.Persistence.EntityFrameworkCore.Contexts;
using MailSender.Infrastructure.MessageBroker.MassTransit.Container;
using MailSender.Infrastructure.Logging.Container;
using MailSender.Infrastructure.Swagger;
using MailSender.Persistence.NoSql.MongoDb.Container;
using MailSender.Infrastructure.Schedule.Hangfire.Container;
using MailSender.Infrastructure.File.Container;
using MailSender.Infrastructure.Mail.Container;
using MailSender.Infrastructure.Sms.NetGsm.Container;
using Microsoft.AspNetCore.Mvc;
using MailSender.Application.Interfaces.DataAccess.Contexts;
using MailSender.Application.Hubs;

namespace MailSender.WebApi
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddMvc(options => options.EnableEndpointRouting = false).AddNewtonsoftJson();
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy",
                    builder => builder
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .SetIsOriginAllowed(origin => true)
                        .AllowCredentials());
            });
           
            services.AddAppLoging();
            services.AddIdentityUser();
            //services.AddEFUnitOfWork<EFMailSenderDbContext>(Configuration.GetValue<string>("ConnectionStrings:MailSenderConnectionDbString"));
            services.AddIdentityContext();
            string mailSenderCs = Configuration.GetValue<string>("ConnectionStrings:MailSenderConnectionDbString");
            string identityCs = Configuration.GetValue<string>("ConnectionStrings:IdentityConnectionDbString");
            services.AddEFUnitOfWork<EFMailSenderDbContext, IdentityDbContext, IIdentityDbContext>(mailSenderCs, identityCs);
            services.AddMongoDb(Configuration);
            services.AddApplicationServices();         
            services.AddHangfireSchedule(Configuration);
            services.AddOutboxPattern();
            services.AddMassTransit(Configuration);
            services.AddFileSerivces();
            services.AddMailConfig(Configuration);
            services.AddNetGsmSms(Configuration);
            services.AddSignalR(opt =>
            {
                opt.EnableDetailedErrors = true;
            });
            services.AddSwaggerGenConfig(Configuration);
        }


        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseCustomExceptionMiddleware(); // En üstte yer almalı
            app.UseIdentityUserInfoMiddleware();
            app.UseCors("CorsPolicy");
            app.UseMvc();
            app.UseRouting();
            app.UseAuthorization();
            app.UseHangfireScheduleDashboard();
            app.ApplicationServices.MailSenderMigrateAndSeed();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<MessageSendHub>("/api/messageSendDetailHub");
            });

            app.UseSwaggerUIConfig(Configuration);
        }
    }
}
