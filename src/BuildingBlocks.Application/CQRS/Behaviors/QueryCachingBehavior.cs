using Mediator;
using Microsoft.Extensions.Caching.Hybrid;

namespace BuildingBlocks.Application.CQRS.Behaviors;

public sealed class QueryCachingBehavior<TMessage, TResponse>(
    HybridCache hybridCache
) : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken
    )
    {
        if (message is not ICacheableQuery cacheableQuery)
        {
            return await next(message, cancellationToken);
        }

        var entryOptions = new HybridCacheEntryOptions
        {
            LocalCacheExpiration = cacheableQuery.Expiration
        };

        return await hybridCache.GetOrCreateAsync(
            cacheableQuery.Key,
            async ct => await next(message, ct),
            entryOptions,
            cancellationToken: cancellationToken
        );
    }
}
