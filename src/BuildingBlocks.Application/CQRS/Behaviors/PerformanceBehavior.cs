using System.Diagnostics;
using Mediator;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Application.CQRS.Behaviors;

public sealed class PerformanceBehavior<TMessage, TResponse>(
    ILogger<PerformanceBehavior<TMessage, TResponse>> logger
) : IPipelineBehavior<TMessage, TResponse>
    where TMessage : notnull, IMessage
{
    private readonly TimeSpan _threshold = TimeSpan.FromMilliseconds(500);

    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken
    )
    {
        var stopwatch = Stopwatch.StartNew();

        TResponse response = await next(message, cancellationToken);

        stopwatch.Stop();

        if (stopwatch.Elapsed > _threshold)
        {
            logger.LogWarning(
                "Slow request: {MessageName} took {ElapsedMilliseconds}ms",
                typeof(TMessage).Name,
                stopwatch.ElapsedMilliseconds);
        }

        return response;
    }
}
