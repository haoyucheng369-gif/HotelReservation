using HotelReservation.Core.Domain.Reservations;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HotelReservation.Core.UseCases.Reservations.Events;

public sealed class ReservationCreatedLoggingHandler(
    ILogger<ReservationCreatedLoggingHandler> logger)
    : INotificationHandler<ReservationCreatedEvent>
{
    public Task Handle(
        ReservationCreatedEvent notification,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Reservation {ReservationId} was created for room {RoomId} from {CheckIn} to {CheckOut}.",
            notification.ReservationId.Value,
            notification.RoomId.Value,
            notification.Period.CheckIn,
            notification.Period.CheckOut);

        return Task.CompletedTask;
    }
}
