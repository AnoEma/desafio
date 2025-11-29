using api_create_evente.Infra.CreateEvent.Command;
using CSharpFunctionalExtensions;

namespace api_create_evente.Infra.CreateEvent;

public interface ICreateEventBus
{
    Task<Result> PublishEvent(CreateEventCommand message, CancellationToken cancellationToken = default);
}