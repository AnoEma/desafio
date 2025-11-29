using Api.Entities;
using Api.Repository;
using CSharpFunctionalExtensions;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Api.Application;

public class DesafioQueryHandler(ICustomerOrderRepository repository, IDistributedCache _cache) : IDesafioQueryHandler
{
    private readonly TimeSpan _cacheExpiry = TimeSpan.FromMinutes(5);
    public async Task<Result<List<CustomerOrderModel>>> HandledAsync(CancellationToken cancellation)
    {
        var result = await repository.GetCustomerOrders(cancellation);
        if (result.IsFailure || !result.Value.Any())
        {
            return Result.Failure<List<CustomerOrderModel>>("Erro....");
        }

        Result<List<CustomerOrderModel>> response = CustomerOrderModel.CreateFromCustomerOrders(result.Value);
        return response;
    }

    public async Task<Result<CustomerOrderModel>> HandledByClientCodeAsync(int customerCode, CancellationToken cancellation)
    {
        string cacheKey = $"Item_{customerCode}";
        var cachedItem = await _cache.GetStringAsync(cacheKey, cancellation);
        if (cachedItem != null)
        {
            var cachedResult = JsonSerializer.Deserialize<CustomerOrderModel>(cachedItem);

            return Result.Success(cachedResult);
        }

        var result = await repository.GetCustomerOrderById(customerCode, cancellation);

        if (result.IsFailure || result.Value is null)
        {
            return Result.Failure<CustomerOrderModel>("Erro...");
        }

        Result<CustomerOrderModel> response = CustomerOrderModel.CreateFromCustomerOrder(result.Value);

        await _cache.SetStringAsync(cacheKey,
          JsonSerializer.Serialize(result.Value),
          new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = _cacheExpiry },
          cancellation
        );
        return response;
    }

    public async Task<Result<OrderModel>> GetOrderCountByCustomerAsync(int customerCode, CancellationToken cancellation)
    {
        string cacheKey = $"Item_{customerCode}";
        var cachedItem = await _cache.GetStringAsync(cacheKey, cancellation);

        if (cachedItem != null)
        {
            var cachedResult = JsonSerializer.Deserialize<OrderModel>(cachedItem);

            return Result.Success(cachedResult);
        }

        var result = await repository.GetCustomerOrderById(customerCode, cancellation);

        if (result.IsFailure || !result.Value.Any())
        {
            return Result.Failure<OrderModel>("Erro...");
        }

        Result<OrderModel> response = OrderModel.Create(result.Value);

        await _cache.SetStringAsync(cacheKey,
          JsonSerializer.Serialize(response.Value),
          new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = _cacheExpiry },
          cancellation
        );

        return response;
    }

    public async Task<Result<TotalOrderModel>> GetTotalOrderValueAsync(int customerCode, CancellationToken cancellation)
    {
        string cacheKey = $"Item_{customerCode}";
        var cachedItem = await _cache.GetStringAsync(cacheKey, cancellation);
        if (cachedItem != null)
        {
            var cachedResult = JsonSerializer.Deserialize<TotalOrderModel>(cachedItem);

            return Result.Success(cachedResult);
        }
        var result = await repository.GetCustomerOrderById(customerCode, cancellation);

        if (result.IsFailure || !result.Value.Any())
        {
            return Result.Failure<TotalOrderModel>("Erro...");
        }

        Result<TotalOrderModel> response = TotalOrderModel.Create(result.Value);

        await _cache.SetStringAsync(cacheKey,
          JsonSerializer.Serialize(response.Value),
          new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = _cacheExpiry },
          cancellation
        );

        return response;
    }
}
