using MassTransit;
using Microsoft.Extensions.Options;

namespace api_create_evente.Infra.CreateEvent;

internal static class DependencyInjectionConfig
{
    internal static void AddCreateEventBusDependency(this IServiceCollection services, IConfiguration configuration)
    {
        AddOptions(services, configuration);

        services.AddMassTransit(rabbitmq =>
        {
            rabbitmq.SetKebabCaseEndpointNameFormatter();

            rabbitmq.UsingRabbitMq((context, config) =>
            {
                SettingsOptions options = context.GetRequiredService<IOptions<SettingsOptions>>().Value;
                config.Host(options.RabbitmqHostName, r =>
                {
                    r.Username(options.RabbitmqUser);
                    r.Password(options.RabbitmqPassword);
                });

                config.ConfigureEndpoints(context);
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
