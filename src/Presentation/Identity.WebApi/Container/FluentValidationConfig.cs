using FluentValidation.AspNetCore;
using FluentValidation;

namespace Identity.WebApi.Container
{
    public static class FluentValidationConfig
    {
        public static void AddFluentValidationConfig(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation(fv =>
            {
                fv.DisableDataAnnotationsValidation = true;
            }
            );
            services.AddValidatorsFromAssemblyContaining<Startup>();
        }
    }
}
