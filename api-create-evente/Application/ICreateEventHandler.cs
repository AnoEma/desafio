using api_create_evente.Application.Model;
using CSharpFunctionalExtensions;

namespace api_create_evente.Application;

public interface ICreateEventHandler
{
    Task<Result> Handle(CreateEventModel model, CancellationToken cancellationToken = default);
}