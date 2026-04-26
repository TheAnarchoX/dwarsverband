using Dwarsverband.Contracts.Events;

namespace Dwarsverband.Application.Abstractions;

public interface IEventPublisher
{
    Task PublishAsync<T>(EventEnvelope<T> envelope, CancellationToken cancellationToken = default);
}
