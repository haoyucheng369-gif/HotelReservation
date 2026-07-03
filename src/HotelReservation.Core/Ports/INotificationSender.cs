using HotelReservation.Core.Domain.Reservations;

namespace HotelReservation.Core.Ports;

public interface INotificationSender
{
    Task SendReservationCreatedAsync(
        ReservationCreatedEvent domainEvent,
        CancellationToken cancellationToken);
}
