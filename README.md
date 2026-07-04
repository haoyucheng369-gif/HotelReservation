# Hotel Reservation

Hotel Reservation is a .NET backend for a hotel room reservation module. The codebase is structured around Hexagonal Architecture, Tactical DDD, CQRS, MediatR, in-process domain events, in-memory adapters, controller-based Web APIs, and automated tests.

The current module supports room availability search, reservation creation, confirmation, cancellation, and overlap prevention for bookings on the same room.

## Capabilities

- Search available rooms by date range.
- Create, confirm, and cancel reservations.
- Prevent overlapping active reservations for the same room.
- Keep business rules in the domain model and use case layer.
- Publish domain events after reservation state changes.
- Isolate infrastructure behind ports and adapters.
- Verify behavior with domain, use case, and API integration tests.

## Architecture

```mermaid
flowchart LR
    WebApi[Driving Adapter<br/>Web API Controllers]
    Core[Core<br/>Domain + Use Cases + Ports]
    Persistence[Driven Adapter<br/>InMemory Persistence]
    Notifications[Driven Adapter<br/>Notifications]

    WebApi -->|commands / queries| Core
    Core -->|ports| Persistence
    Core -->|ports| Notifications
```

The core owns the business model, use cases, and port interfaces. Adapters depend on the core and provide technical entry points or implementations. The core does not depend on ASP.NET Core, persistence, or notification infrastructure.

## Request Flow

```mermaid
sequenceDiagram
    participant Client
    participant Controller
    participant MediatR
    participant Handler
    participant Domain
    participant Adapter
    participant Events

    Client->>Controller: POST /reservations
    Controller->>MediatR: CreateReservationCommand
    MediatR->>Handler: Handle(command)
    Handler->>Adapter: Load room and check overlap
    Handler->>Domain: Reservation.Create(...)
    Domain-->>Handler: Reservation aggregate
    Handler->>Adapter: Save reservation
    Handler->>Events: Dispatch ReservationCreatedEvent
    Handler-->>Controller: ReservationId
    Controller-->>Client: 201 Created
```

## Domain Events

Reservation state changes record domain events on the aggregate. Use case handlers save the aggregate, dispatch its pending events through MediatR, and then clear them to avoid duplicate publication.

```mermaid
flowchart LR
    Reservation[Reservation Aggregate]
    Dispatcher[IDomainEventDispatcher]
    MediatR[MediatR Publish]
    Logging[ReservationCreatedLoggingHandler]
    Notification[ReservationCreatedNotificationHandler]
    Sender[INotificationSender]

    Reservation -->|ReservationCreatedEvent| Dispatcher
    Dispatcher --> MediatR
    MediatR --> Logging
    MediatR --> Notification
    Notification --> Sender
```

This is in-process publish/subscribe. It decouples the use case from follow-up actions such as logging and notifications. Cross-process delivery can be added later through another adapter, such as an outbox or message broker publisher.

## Reservation Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Pending: create
    Pending --> Confirmed: confirm
    Pending --> Cancelled: cancel
    Confirmed --> Cancelled: cancel
    Cancelled --> [*]
```

## Project Structure

```text
src/
  HotelReservation.Core                    Domain model, use cases, ports
  HotelReservation.Adapter.WebApi          HTTP API adapter and Swagger surface
  HotelReservation.Adapter.Persistence     InMemory persistence adapter
  HotelReservation.Adapter.Notifications   Notification adapter boundary
  HotelReservation.Bootstrapper            Dependency injection composition

tests/
  HotelReservation.Core.Tests              Domain behavior
  HotelReservation.UseCases.Tests          Command/query handler behavior
  HotelReservation.Integration.Tests       API pipeline behavior
```

## Domain Model

| Concept | Implementation |
| --- | --- |
| Aggregate root | `Reservation` |
| Entity | `Room` |
| Value objects | `DateRange`, `GuestInfo` |
| Strongly typed IDs | `ReservationId`, `RoomId`, `GuestId`, `HotelId` |
| Domain events | `ReservationCreatedEvent`, `ReservationConfirmedEvent`, `ReservationCancelledEvent` |
| Ports | `IReservationRepository`, `IRoomRepository`, `IClock`, `IDomainEventDispatcher`, `INotificationSender` |

## Use Cases

Commands:

- `CreateReservationCommand`
- `ConfirmReservationCommand`
- `CancelReservationCommand`

Queries:

- `SearchAvailableRoomsQuery`

## API

Run the Web API:

```powershell
dotnet run --project .\src\HotelReservation.Adapter.WebApi\HotelReservation.Adapter.WebApi.csproj --launch-profile http
```

Swagger UI:

```text
http://localhost:5167/swagger
```

Main endpoints:

- `GET /rooms/available`
- `POST /reservations`
- `POST /reservations/{reservationId}/confirm`
- `POST /reservations/{reservationId}/cancel`

## Verification

```powershell
dotnet build .\HotelReservation.slnx
dotnet test .\HotelReservation.slnx
```
