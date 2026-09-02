# Hotel Reservation

.NET backend for a hotel room reservation module built with Hexagonal Architecture, Tactical DDD, CQRS, MediatR, in-process domain events, controller-based Web APIs, and automated tests.

The module supports availability search, reservation creation, confirmation, cancellation, and overlap prevention for bookings on the same room.

## Architecture

```mermaid
flowchart LR
    WebApi[Driving Adapter<br/>Web API]
    Core[Core<br/>Domain + Use Cases + Ports]
    Persistence[Driven Adapter<br/>InMemory Persistence]
    Notifications[Driven Adapter<br/>Notifications]

    WebApi -->|Command / Query| Core
    Core -->|Repository Ports| Persistence
    Core -->|Notification Port| Notifications
```

The core owns the domain model, use cases, and ports. Adapters depend on the core and provide HTTP entry points or infrastructure implementations.

## Request Flow

```mermaid
sequenceDiagram
    participant API as Web API
    participant MediatR
    participant UseCase as Command Handler
    participant Domain
    participant Adapter
    participant Events

    API->>MediatR: CreateReservationCommand
    MediatR->>UseCase: Handle
    UseCase->>Adapter: Get room / check overlap
    UseCase->>Domain: Reservation.Create
    UseCase->>Adapter: Save reservation
    UseCase->>Events: Dispatch domain events
    Events-->>UseCase: Logging + notification handlers
    UseCase-->>API: ReservationId
```

## Implementation Map

| Area | Implementation |
| --- | --- |
| Aggregate root | `Reservation` |
| Entity | `Room` |
| Value objects | `DateRange`, `GuestInfo` |
| Strongly typed IDs | `ReservationId`, `RoomId`, `GuestId`, `HotelId` |
| Commands | `CreateReservationCommand`, `ConfirmReservationCommand`, `CancelReservationCommand` |
| Query | `SearchAvailableRoomsQuery` |
| Ports | `IReservationRepository`, `IRoomRepository`, `IClock`, `IDomainEventDispatcher`, `INotificationSender` |
| Adapters | Web API, InMemory persistence, logging notification sender |
| Domain events | `ReservationCreatedEvent`, `ReservationConfirmedEvent`, `ReservationCancelledEvent` |

## Project Structure

```text
src/
  HotelReservation.Core                    Domain, use cases, ports
  HotelReservation.Adapter.WebApi          Controllers, contracts, Swagger
  HotelReservation.Adapter.Persistence     InMemory repositories
  HotelReservation.Adapter.Notifications   Notification implementation
  HotelReservation.Bootstrapper            Dependency injection

tests/
  HotelReservation.Core.Tests              Domain behavior
  HotelReservation.UseCases.Tests          Handler behavior
  HotelReservation.Integration.Tests       API pipeline behavior
```

## API

```text
GET  /rooms/available
POST /reservations
POST /reservations/{reservationId}/confirm
POST /reservations/{reservationId}/cancel
```

Run the API:

```powershell
dotnet run --project .\src\HotelReservation.Adapter.WebApi\HotelReservation.Adapter.WebApi.csproj --launch-profile http
```

Swagger:

```text
http://localhost:5167/swagger
```

## Verification

```powershell
dotnet build .\HotelReservation.slnx
dotnet test .\HotelReservation.slnx
```
