using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using System.Reflection;

namespace MailSender.Infrastructure.Swagger
{
    public static class SwaggerConfig
    {
        public static void UseSwaggerUIConfig(this IApplicationBuilder app, IConfiguration configuration)
        {
            string name = configuration.GetValue<string>("Project:Name");
            string version = configuration.GetValue<string>("Project:Version");
            app.UseSwagger()
               .UseSwaggerUI(options =>
               {
                   options.RoutePrefix = "swagger";
                   options.SwaggerEndpoint($"/swagger/{version}/swagger.json", name);
               });
        }
        public static void AddSwaggerGenConfig(this IServiceCollection services, IConfiguration configuration)
        {
            string name = configuration.GetValue<string>("Project:Name");
            string version = configuration.GetValue<string>("Project:Version");

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc(version, new OpenApiInfo
                {
                    Title = name,
                    Version = version,
                    Description = name
                });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme."
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type=ReferenceType.SecurityScheme,
                                Id="Bearer"
                            }
                        },
                        new string[]{}
                    }
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);
            });
        }
    }
}
