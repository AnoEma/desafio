using Api.Repository.Querys;
using CSharpFunctionalExtensions;

namespace Api.Repository;

public interface ICustomerOrderRepository
{
    Task<Result<List<CustomerOrder>>> GetCustomerOrders(CancellationToken cancellation);
    Task<Result<List<CustomerOrder>>> GetCustomerOrderById(int codigoCliente, CancellationToken cancellation);
}