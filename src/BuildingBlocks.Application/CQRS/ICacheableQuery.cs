namespace BuildingBlocks.Application.CQRS;

public interface ICacheableQuery
{
    string Key { get; }
    TimeSpan Expiration { get; } 
}
