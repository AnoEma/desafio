using Api.Entities;
using CSharpFunctionalExtensions;

namespace Api.Application;

public interface IDesafioQueryHandler
{
    Task<Result<OrderModel>> GetOrderCountByCustomerAsync(int customerCode, CancellationToken cancellation);
    Task<Result<TotalOrderModel>> GetTotalOrderValueAsync(int customerCode, CancellationToken cancellation);
    Task<Result<List<CustomerOrderModel>>> HandledAsync(CancellationToken cancellation);
    Task<Result<CustomerOrderModel>> HandledByClientCodeAsync(int customerCode, CancellationToken cancellation);
}