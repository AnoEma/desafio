using MassTransit;
using Microsoft.Extensions.Options;

namespace Worker.Event;

internal static class DependencyInjectionConfig
{
    internal static void AddEventBusDependency(this IServiceCollection services, IConfiguration configuration)
    {
        AddOptions(services, configuration);

        services.AddMassTransit(rabbitmq =>
        {
            rabbitmq.AddConsumer<EventBus>();

            rabbitmq.UsingRabbitMq((context, config) =>
            {
                SettingsOptions options = context.GetRequiredService<IOptions<SettingsOptions>>().Value;

                config.Host((options.RabbitmqHostName), r =>
                {
                    r.Username(options.RabbitmqUser);
                    r.Password(options.RabbitmqPassword);
                });

                config.ReceiveEndpoint("queue_name", endpoint =>
                {
                    endpoint.PrefetchCount = 10;
                    endpoint.UseMessageRetry(p => p.Interval(3, 100));
                    endpoint.UseRawJsonDeserializer(RawSerializerOptions.All, isDefault: true);
                    endpoint.ConfigureConsumer<EventBus>(context);
                });
            });
        });
    }
    private static void AddOptions(IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions<SettingsOptions>()
            .Bind(configuration.GetSection(nameof(SettingsOptions)));
    }
}
