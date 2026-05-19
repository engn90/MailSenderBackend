using FluentValidation;
using MailSender.Application.Handlers.Behaviors;
using MailSender.Application.Interfaces.Models;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.MessageBroker;
using MailSender.Application.Models.Common;
using MailSender.Application.Services;
using MediatR;
using MediatR.Pipeline;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MailSender.Application.Container
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, Type type = null)
        {
            var assemblyList = Assembly.GetExecutingAssembly();

            services.AddMediatR(cfg => { cfg.RegisterServicesFromAssembly(assemblyList); });
            if (type != null)
                services.AddAutoMapper(type);
            else
                services.AddAutoMapper(assemblyList);

            services.AddValidatorsFromAssembly(assemblyList);
            services.AddTransient(typeof(IRequestExceptionHandler<,,>), typeof(ExceptionHandlingBehavior<,,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            services.AddScoped<ITemplateService, TemplateService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<ISendService, SendService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<INoSqlService, NoSqlService>();
            services.AddScoped<IContentService, ContentService>();
            services.AddScoped<IMailSendService, MailSendService>();

            return services;
        }
        public static IServiceCollection AddOutboxPattern(this IServiceCollection services)
        {
            services.AddHostedService<WorkerService>();
            services.AddScoped<OutboxProcessor>();

            return services;
        }
        public static IServiceCollection AddIdentityUser(this IServiceCollection services)
        {
            services.AddScoped<IIdentityUser, IdentityUser>();
            return services;
        }

    }
}
