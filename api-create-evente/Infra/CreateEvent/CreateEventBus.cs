using api_create_evente.Infra.CreateEvent.Command;
using CSharpFunctionalExtensions;
using MassTransit;

namespace api_create_evente.Infra.CreateEvent;

public class CreateEventBus(ILogger<CreateEventBus> logger, IPublishEndpoint publishEndpoint) : ICreateEventBus
{
    public async Task<Result> PublishEvent(CreateEventCommand command, CancellationToken cancellationToken = default)
    {
        if (command is null)
        {
            logger.LogWarning("Received a null message in the queue.");
            return Result.Failure("Error...");
        }
        await publishEndpoint.Publish(command, cancellationToken);

        logger.LogInformation("Message published successfully.");

        return Result.Success();
    }
}