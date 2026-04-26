namespace Dwarsverband.Contracts.Events;

public static class EventEnvelope
{
    public static EventEnvelope<T> Create<T>(
        string type,
        T data,
        string producer,
        string subject,
        string? correlationId = null,
        string? causationId = null)
    {
        return new EventEnvelope<T>(
            Guid.NewGuid(),
            type,
            DateTimeOffset.UtcNow,
            correlationId,
            causationId,
            producer,
            subject,
            data);
    }
}

public sealed record EventEnvelope<T>(
    Guid Id,
    string Type,
    DateTimeOffset OccurredAt,
    string? CorrelationId,
    string? CausationId,
    string Producer,
    string Subject,
    T Data);
