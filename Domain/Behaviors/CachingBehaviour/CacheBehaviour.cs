using Domain.DTO;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using System.Reflection;
using System.Text.Json;

public class CacheBehaviour<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
{
    private readonly IMemoryCache _cache;

    public CacheBehaviour(IMemoryCache cache)
    {
        _cache = cache;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var cacheAttribute = typeof(TRequest)
            .GetCustomAttribute<CacheAttribute>();

        // ❌ If no cache attribute → skip caching
        if (cacheAttribute == null)
        {
            return await next();
        }
      
        var cacheKey = $"{typeof(TRequest).Name}:{JsonSerializer.Serialize(request)}";

        // ✅ Check cache
        if (_cache.TryGetValue(cacheKey, out TResponse cachedResponse))
        {
            return cachedResponse;
        }

        // DB call
        var response = await next();

        // Store cache
        _cache.Set(
            cacheKey,
            response,
            TimeSpan.FromMinutes(cacheAttribute.ExpirationMinutes)
        );

        return response;
    }
}