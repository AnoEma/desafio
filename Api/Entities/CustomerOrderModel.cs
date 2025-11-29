using Api.Repository.Querys;
using CSharpFunctionalExtensions;

namespace Api.Entities;

public record CustomerOrderModel
(
   int CustomerCode,
   List<Order> Orders
)
{
    internal static Result<List<CustomerOrderModel>> CreateFromCustomerOrders(List<Repository.Querys.CustomerOrder> customerOrders)
    {
        if (customerOrders == null || !customerOrders.Any())
            return Result.Failure<List<CustomerOrderModel>>("No customer orders provided");

        List<CustomerOrderModel> orderModels = [];

        foreach (var customerOrder in customerOrders)
        {
            var orderModel = new CustomerOrderModel(
                CustomerCode: customerOrder.CodigoCliente,
                Orders:
                [
                   new(
                       OrderCode: customerOrder.CodigoPedido,
                       Itens: MapOrderItems(customerOrder.Itens)
                   )
                ]
            );
            orderModels.Add(orderModel);
        }

        return Result.Success(orderModels);
    }

    internal static Result<CustomerOrderModel> CreateFromCustomerOrder(List<Repository.Querys.CustomerOrder> customerOrder)
    {
        if (!customerOrder.Any())
            return Result.Failure<CustomerOrderModel>("Customer order cannot be null");

        CustomerOrderModel orderModel = new(
            CustomerCode: customerOrder.First().CodigoCliente,
            Orders: customerOrder.Select(order => new Order(
                OrderCode: order.CodigoPedido,
                Itens: MapOrderItems(order.Itens)
            )).ToList()
        );

        return Result.Success(orderModel);
    }

    private static List<OrderItem> MapOrderItems(List<Repository.Querys.Item> items)
    {
        if (items == null || !items.Any())
            return new List<OrderItem>();

        return items.Select(item => new OrderItem(
            Product: item.Produto,
            Quantity: item.Quantidade,
            Price: item.Preco
        )).ToList();
    }
}

public record Order
(
    int OrderCode,
    List<OrderItem> Itens
);
public record OrderItem
(
    string Product,
    int Quantity,
    decimal Price
);
