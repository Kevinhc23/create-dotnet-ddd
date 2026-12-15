using __CODE__.Domain.Common;

namespace __CODE__.Domain.Events;

public sealed record ProductCreatedEvent(Guid ProductId) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; } = DateTimeOffset.UtcNow;
}
