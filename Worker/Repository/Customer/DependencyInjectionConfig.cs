namespace Worker.Repository.Customer;

internal static class DependencyInjectionConfig
{
    internal static void AddCustomerRepositoryDependency(this IServiceCollection services)
    {
        services.AddScoped<ICustomerOrderRepository, CustomerOrderRepository>();
    }
}
