using MailSender.Application.Contracts.Models.Events;
using MailSender.Application.Interfaces.MessageBroker;
using MailSender.Application.MessageBroker;
using MailSender.Application.MessageBroker.Consumers;
using MailSender.Infrastructure.MessageBroker.MassTransit.Consumer;
using MailSender.Infrastructure.MessageBroker.MassTransit.Filters;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NodaTime;
using NodaTime.Serialization.SystemTextJson;
using System.Reflection;

namespace MailSender.Infrastructure.MessageBroker.MassTransit.Container
{
    public static class ConfigureService
    {
        public static void AddMassTransit(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<RabbitMqSettings>(configuration.GetSection(nameof(RabbitMqSettings)));

            services.AddScoped<IEventBus, MTEventBus>();
            services.AddScoped<InboxProcessor>();
            services.AddMassTransit(configure =>
            {
                configure.SetKebabCaseEndpointNameFormatter();

                var entryAssembly = Assembly.GetEntryAssembly();

                configure.AddConsumer<MTGenericConsumer<MessageSendStartedEventHandler, MessageSendStartedEvent>>();
                configure.AddConsumer<MTGenericConsumer<MessageSendUploadedEventHandler, MessageSendUploadedEvent>>();
                configure.AddConsumer<MTGenericConsumer<MessageSendDetailContentCreatedEventHandler, MessageSendDetailContentCreatedEvent>>();


                configure.UsingRabbitMq((context, configurator) =>
                {
                    configurator.ConfigureJsonSerializerOptions(options =>
                    {
                        options.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);

                        return options;
                    });

                    RabbitMqSettings rabbitSettings = new RabbitMqSettings();
                    using (var scope = services.BuildServiceProvider().CreateScope())
                    {
                        rabbitSettings = scope.ServiceProvider.GetRequiredService<IOptions<RabbitMqSettings>>().Value;
                    }
                    var host = new Uri("rabbitmq://" + rabbitSettings.EventBusConnection);

                    configurator.Host(host, h =>
                    {
                        h.Username(rabbitSettings.EventBusUserName);
                        h.Password(rabbitSettings.EventBusPassword);
                    });

                    configurator.UseCircuitBreaker(cb =>
                    {
                        cb.TrackingPeriod = TimeSpan.FromMinutes(1);
                        cb.TripThreshold = 15;
                        cb.ActiveThreshold = 10;
                        cb.ResetInterval = TimeSpan.FromMinutes(5);
                    });

                    configurator.UseMessageRetry(r =>
                    {
                        r.Ignore(typeof(ArgumentException),
                                 typeof(ArgumentNullException),
                                 typeof(ArgumentOutOfRangeException),
                                 typeof(IndexOutOfRangeException),
                                 typeof(DivideByZeroException),
                                 typeof(InvalidCastException));

                        r.Intervals(new[] { 1, 2, 4, 8, 16 }.Select(t => TimeSpan.FromSeconds(t)).ToArray());
                    });


                    configurator.ReceiveEndpoint(rabbitSettings.SubscriptionClientName, e =>
                    {
                        e.UseConcurrencyLimit(1);
                        e.UseConsumeFilter(typeof(InboxFilter<>), context);
                        e.ConfigureConsumers(context);
                    });
                });
            });
        }
    }
}
