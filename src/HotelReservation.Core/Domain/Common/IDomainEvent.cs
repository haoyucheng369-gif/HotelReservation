using MediatR;

namespace HotelReservation.Core.Domain.Common;

public interface IDomainEvent : INotification
{
    DateTimeOffset OccurredAt { get; }
}
