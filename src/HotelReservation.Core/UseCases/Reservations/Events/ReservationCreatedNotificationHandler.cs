using HotelReservation.Core.Domain.Reservations;
using HotelReservation.Core.Ports;
using MediatR;

namespace HotelReservation.Core.UseCases.Reservations.Events;

public sealed class ReservationCreatedNotificationHandler(
    INotificationSender notificationSender)
    : INotificationHandler<ReservationCreatedEvent>
{
    public Task Handle(
        ReservationCreatedEvent notification,
        CancellationToken cancellationToken)
    {
        return notificationSender.SendReservationCreatedAsync(notification, cancellationToken);
    }
}
