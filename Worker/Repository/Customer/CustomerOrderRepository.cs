using Worker.DataConfiguration;
using Worker.Repository.Customer.Commands;

namespace Worker.Repository.Customer;

public class CustomerOrderRepository(InfrastructureDbContext context) : ICustomerOrderRepository
{
    public async Task CreateOrder(CustomerOrder command, CancellationToken cancellation)
    {
        await context.CustomerOrders.AddAsync(command, cancellation);
        await context.SaveChangesAsync(cancellation);
    }
}
