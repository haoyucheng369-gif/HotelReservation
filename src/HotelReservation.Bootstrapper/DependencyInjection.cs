using HotelReservation.Adapter.Notifications;
using HotelReservation.Adapter.Persistence;
using HotelReservation.Core;
using HotelReservation.Core.Ports;
using HotelReservation.Core.UseCases.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelReservation.Bootstrapper;

public static class DependencyInjection
{
    public static IServiceCollection AddHotelReservationCore(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssemblyContaining<HotelReservation.Core.AssemblyMarker>();
        });

        services.AddTransient<IDomainEventDispatcher, MediatRDomainEventDispatcher>();
        services.AddPersistenceAdapter();
        services.AddNotificationsAdapter();

        return services;
    }
}
