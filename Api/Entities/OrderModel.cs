using Api.Repository.Querys;
using CSharpFunctionalExtensions;

namespace Api.Entities;

public record OrderModel
(
    int CodigoCliente,
    int OrderCount
)
{
    internal static Result<OrderModel> Create(List<CustomerOrder> value)
    {
        if (value == null || !value.Any())
            return Result.Failure<OrderModel>("A lista de pedidos está vazia.");

        OrderModel response = new(
            CodigoCliente: value.First().CodigoCliente, 
            OrderCount: value.Sum(x => x.Itens?.Count ?? 0)
        );

        return response;
    }
}
