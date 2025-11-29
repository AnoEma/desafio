using Api.Repository.Querys;
using CSharpFunctionalExtensions;

namespace Api.Entities;

public record TotalOrderModel
(
    int CodigoCliente,
    decimal TotalOrder
)
{
    internal static Result<TotalOrderModel> Create(List<CustomerOrder> orders)
    {
        if (orders == null || !orders.Any())
            return Result.Failure<TotalOrderModel>("Orders list cannot be null or empty");

        TotalOrderModel response = new(
            CodigoCliente: orders.First().CodigoCliente, 
            TotalOrder: orders.Sum(x => CalculateOrderTotal(x.Itens))
        );

        return Result.Success(response);
    }

    private static decimal CalculateOrderTotal(List<Repository.Querys.Item> items)
    {
        if (items == null || !items.Any())
            return 0;

        return items.Sum(item => item.Preco);
    }
}
