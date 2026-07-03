using HotelReservation.Core.Domain.Reservations;
using HotelReservation.Core.Ports;
using Microsoft.Extensions.Logging;

namespace HotelReservation.Adapter.Notifications;

public sealed class LoggingNotificationSender(
    ILogger<LoggingNotificationSender> logger) : INotificationSender
{
    public Task SendReservationCreatedAsync(
        ReservationCreatedEvent domainEvent,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Notification prepared for reservation {ReservationId}.",
            domainEvent.ReservationId.Value);

        return Task.CompletedTask;
    }
}
