namespace BuildingBlocks.Domain;

public abstract class DomainEvent : IDomainEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime OccurredAtUtc { get; init; } = DateTimeOffset.Now.UtcDateTime;
}
