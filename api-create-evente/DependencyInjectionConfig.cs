using api_create_evente.Application;
using api_create_evente.Infra.CreateEvent;

namespace api_create_evente;

public static class DependencyInjectionConfig
{
    internal static void AddDependencyInjection(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddCreateEventBusDependency(configuration);

        services.AddScoped<ICreateEventHandler, CreateEventHandler>();

        services.AddScoped<ICreateEventBus, CreateEventBus>();
    }
}