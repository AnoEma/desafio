
using Api.Application;
using Api.Entities;
using Api.Extentions;
using Microsoft.AspNetCore.Mvc;
using Monad = CSharpFunctionalExtensions;


namespace Api;

public static class DesafioEndpoint
{
    public static void AddDesafioRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder desafioApi = app
            .MapGroup("/desafio")
            .WithSummary("Handel desafio api")
            .WithTags("desafio");

        desafioApi
            .MapGet("/", GetAllOrder)
            .WithName(nameof(GetAllOrder));

        desafioApi
            .MapGet("/order/count/{customerCode:int}", GetOrderCount)
            .WithName(nameof(GetOrderCount));

        desafioApi
            .MapGet("/total/balance/{customerCode:int}", GetTotalOrder)
            .WithName(nameof(GetTotalOrder));

        desafioApi
            .MapGet("order/{customerCode:int}", GetOrder)
            .WithName(nameof(GetOrder));
    }

    private static async Task<IResult> GetAllOrder(
        [FromServices] IDesafioQueryHandler queryHandler,
        CancellationToken cancellation
    )
    {
        Monad.Result<List<CustomerOrderModel>> result = await queryHandler.HandledAsync(cancellation);

        return result.ToActionResult();
    }

    private static async Task<IResult> GetOrderCount(
        [FromServices] IDesafioQueryHandler queryHandler,
        [FromRoute] int customerCode,
        CancellationToken cancellation
    )
    {
        Monad.Result<OrderModel> result = await queryHandler.GetOrderCountByCustomerAsync(customerCode, cancellation);

        return result.ToActionResult();
    }

    private static async Task<IResult> GetTotalOrder(
         [FromServices] IDesafioQueryHandler queryHandler,
         [FromRoute] int customerCode,
        CancellationToken cancellation
    )
    {
        Monad.Result<TotalOrderModel> result = await queryHandler.GetTotalOrderValueAsync(customerCode, cancellation);

        return result.ToActionResult();
    }

    private static async Task<IResult> GetOrder(
        [FromServices] IDesafioQueryHandler queryHandler,
        [FromRoute] int customerCode,
        CancellationToken cancellation
    )
    {
        Monad.Result<CustomerOrderModel> result = await queryHandler.HandledByClientCodeAsync(customerCode, cancellation);

        return result.ToActionResult();
    }
}
