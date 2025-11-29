using api_create_evente.Application.Model;
using api_create_evente.Infra.CreateEvent;
using api_create_evente.Infra.CreateEvent.Command;
using CSharpFunctionalExtensions;
using Microsoft.AspNetCore.Http.HttpResults;

namespace api_create_evente.Application;

public class CreateEventHandler(ILogger<CreateEventHandler> logger, ICreateEventBus eventBus) : ICreateEventHandler
{
    public async Task<Result> Handle(CreateEventModel model, CancellationToken cancellationToken = default)
    {
        CreateEventCommand command = CreateEventCommand.Create(model);
        if (command is null)
        {
            logger.LogError("Received a null command in the queue.");
            return Result.Failure("Error...");
        }
        var result = await eventBus.PublishEvent(command, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("Failed to publish the command.");
            return Result.Failure(result.Error);
        }

        logger.LogInformation("Command published successfully.");
        return Result.Success();
    }
}