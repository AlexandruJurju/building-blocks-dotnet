using Ardalis.Result;
using Mediator;
using Microsoft.Extensions.Caching.Hybrid;

namespace BuildingBlocks.Application.CQRS.Behaviors;

public sealed class CommandCacheInvalidationBehavior<TMessage, TResponse>(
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
        if (message is not ICacheInvalidatingCommand invalidator)
        {
            return await next(message, cancellationToken);
        }

        TResponse response = await next(message, cancellationToken);

        if (response is not Result { IsSuccess: true })
        {
            return response;
        }

        foreach (string key in invalidator.CacheKeys)
        {
            await hybridCache.RemoveAsync(key, cancellationToken);
        }

        return response;
    }
}
