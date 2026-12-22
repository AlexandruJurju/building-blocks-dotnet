namespace BuildingBlocks.Application.CQRS;

public interface ICacheInvalidatingCommand
{
    IEnumerable<string> CacheKeys { get; }
}
