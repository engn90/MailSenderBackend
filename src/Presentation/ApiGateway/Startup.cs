using ApiGateway.Container;
using MMLib.Ocelot.Provider.AppConfiguration;
using Ocelot.DependencyInjection;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    private readonly IConfiguration _configuration;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddCors();

        string authenticationProviderKey = "IdentityApiKey";
        services.AddAuthentication()
         .AddIdentityServerAuthentication(authenticationProviderKey, options =>
         {
             options.Authority = _configuration.GetValue<string>("IdentityServerAuthority");
             options.ApiName = _configuration.GetValue<string>("ApiResourceName");
             options.RequireHttpsMetadata = false;
             options.SaveToken = true;
         });

        services.AddOcelot(_configuration)
            .AddAppConfiguration();
        services.AddSwaggerForOcelot(_configuration);
        services.AddControllers();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {

        app.UseCors(x => x
               .AllowAnyMethod()
               .AllowAnyHeader()
               .SetIsOriginAllowed(origin => true) // allow any origin
               .AllowCredentials()); // allow credentials
        app.UseStaticFiles();

        app.UseSwaggerForOcelotUI(opt =>
        {
            opt.PathToSwaggerGenerator = "/swagger/docs";
        });

        app.UseCustomOcelotMiddleware(options =>
        {
            options.ClaimRequestUrl = _configuration.GetValue<string>("ClaimRequestUrl");
        });
    }
}