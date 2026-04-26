using Dwarsverband.Contracts.Events;

namespace Dwarsverband.Application.Abstractions;

public interface IEventConsumer
{
    Task StartAsync<T>(
        string queueName,
        string eventType,
        Func<EventEnvelope<T>, CancellationToken, Task> handler,
        CancellationToken cancellationToken = default);
}
