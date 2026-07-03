using HotelReservation.Core.Domain.Common;

namespace HotelReservation.Core.Ports;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        CancellationToken cancellationToken);
}
