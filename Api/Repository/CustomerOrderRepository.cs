using Api.DataConfiguration;
using Api.Repository.Querys;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;

namespace Api.Repository;

public class CustomerOrderRepository(InfrastructureDbContext context) : ICustomerOrderRepository
{
    public async Task<Result<List<CustomerOrder>>> GetCustomerOrderById(int customerCode, CancellationToken cancellation)
    {
       var result = await context.CustomerOrders
            .AsNoTracking()
            .Where(x => x.CodigoCliente == customerCode)
            .ToListAsync(cancellation);

        return result;
    }

    public async Task<Result<List<CustomerOrder>>> GetCustomerOrders(CancellationToken cancellation)
    {
        Result<List<CustomerOrder>> result = await context
            .CustomerOrders
            .AsNoTracking()
            .ToListAsync(cancellation);

        return result;
    }
}
