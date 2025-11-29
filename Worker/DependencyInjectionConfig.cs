using Microsoft.EntityFrameworkCore;
using Worker.DataConfiguration;
using Worker.Event;
using Worker.Repository.Customer;

namespace Worker;

internal static class DependencyInjectionConfig
{
    internal static void AddDependencyInjection(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<InfrastructureDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DesafioDataBase"));
        });

        services.AddEventBusDependency(configuration);
        services.AddCustomerRepositoryDependency();
    }
}
