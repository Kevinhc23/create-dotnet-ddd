namespace __CODE__.Domain.Common;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
