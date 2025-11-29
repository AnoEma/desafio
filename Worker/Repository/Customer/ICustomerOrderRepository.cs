using Worker.Repository.Customer.Commands;

namespace Worker.Repository.Customer;

public interface ICustomerOrderRepository
{
    Task CreateOrder(CustomerOrder command, CancellationToken cancellation);
}