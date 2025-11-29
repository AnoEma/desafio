using Api.Application;
using Api.DataConfiguration;
using Api.Repository;
using Microsoft.EntityFrameworkCore;

namespace Api;

public static class DependencyInjectionConfig
{
    internal static void AddDependencyInjection(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<InfrastructureDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DesafioDataBase"));
        });

        services.AddScoped<IDesafioQueryHandler, DesafioQueryHandler>();

        services.AddScoped<ICustomerOrderRepository, CustomerOrderRepository>();

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis");
            options.InstanceName = "SampleInstance";
        });
    }
}
