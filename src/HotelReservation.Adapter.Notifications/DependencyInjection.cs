using HotelReservation.Core.Ports;
using Microsoft.Extensions.DependencyInjection;

namespace HotelReservation.Adapter.Notifications;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationsAdapter(this IServiceCollection services)
    {
        services.AddSingleton<INotificationSender, LoggingNotificationSender>();

        return services;
    }
}
