using Identity.WebApi.Container;
using MailSender.Application.Container;
using MailSender.Infrastructure.Logging.Container;
using MailSender.Infrastructure.Swagger;
using MailSender.Persistence.EntityFrameworkCore.Container;
using MailSender.Persistence.EntityFrameworkCore.Contexts;

namespace Identity.WebApi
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
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy",
                    builder => builder
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .SetIsOriginAllowed(origin => true)
                        .AllowCredentials());
            });
            services.AddHttpClient();
            services.AddAppLoging();
            services.AddIdentityUser();
            services.AddEFUnitOfWork<IdentityDbContext>(Configuration.GetValue<string>("ConnectionStrings:IdentityConnectionDbString"));
            services.AddAutoMapper(typeof(Startup));
            services.AddSwaggerGenConfig(Configuration);
            services.AddFluentValidationConfig();
            services.AddLdapService(Configuration);
            services.ConfigureIdentityServer4(Configuration);
            services.AddIdentityAppServices();
        }


        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseCustomExceptionMiddleware(); // En üstte yer almalı
            app.UseIdentityUserInfoMiddleware();
            app.UseCors("CorsPolicy");
            app.UseMvc();
            app.UseRouting();
            app.UseIdentityServer();
            app.UseAuthorization();
            app.ApplicationServices.IdentityServeMigrateAndSeed(Configuration);
            app.UseSwaggerUIConfig(Configuration);
        }
    }
}
