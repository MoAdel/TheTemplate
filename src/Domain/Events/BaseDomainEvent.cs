namespace Domain.Events;

/// <summary>
/// Base class for domain events
/// </summary>
public abstract class BaseDomainEvent : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

