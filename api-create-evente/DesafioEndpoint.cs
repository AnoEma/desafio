using api_create_evente.Application;
using api_create_evente.Application.Model;
using api_create_evente.Extentions;
using Microsoft.AspNetCore.Mvc;
using Monad = CSharpFunctionalExtensions;

namespace api_create_evente;

public static class DesafioEndpoint
{
    public static void AddDesafioRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder desafioApi = app
            .MapGroup("/desafio")
            .WithSummary("Handel desafio api")
            .WithTags("desafio");

        desafioApi
            .MapPost("/", CreateOrder)
            .WithName(nameof(CreateOrder))
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError);
    }

    private static async Task<IResult> CreateOrder(
        [FromServices] ICreateEventHandler createEventHandler,
        [FromBody] CreateEventModel createEventModel,
        CancellationToken cancellation)
    {
        Monad.Result result = await createEventHandler.Handle(createEventModel, cancellation);
        return result.ToActionResult();
    }
}