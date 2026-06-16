# Data Model: Event Browsing & Simple Booking

**Feature**: 001-event-browsing-booking
**Date**: 2026-06-16

## Entities

### Venue

Represents a physical location where events are held.

| Field    | Type   | Constraints              |
|----------|--------|--------------------------|
| Id       | int    | PK, auto-increment       |
| Name     | string | required, max 200 chars  |
| Address  | string | required, max 500 chars  |
| Capacity | int    | required, > 0            |

---

### Performer

Represents the act or team appearing at an event.

| Field       | Type   | Constraints               |
|-------------|--------|---------------------------|
| Id          | int    | PK, auto-increment        |
| Name        | string | required, max 200 chars   |
| Description | string | required, max 1000 chars  |

---

### Event

Represents a live happening at a specific date and time.

| Field       | Type           | Constraints                         |
|-------------|----------------|-------------------------------------|
| Id          | int            | PK, auto-increment                  |
| Name        | string         | required, max 200 chars             |
| Description | string         | required, max 2000 chars            |
| EventDate   | DateTimeOffset | required                            |
| VenueId     | int            | FK → Venue.Id, required             |
| PerformerId | int            | FK → Performer.Id, required         |

---

### Ticket

Represents one seat at one event.

| Field      | Type         | Constraints                           |
|------------|--------------|---------------------------------------|
| Id         | int          | PK, auto-increment                    |
| EventId    | int          | FK → Event.Id, required               |
| Section    | string       | required, max 50 chars                |
| Row        | string       | required, max 10 chars                |
| SeatNumber | string       | required, max 10 chars                |
| Price      | decimal      | required, precision(10,2), > 0        |
| Status     | TicketStatus | required, default = Available         |
| BookingId  | int?         | FK → Booking.Id, nullable             |

**TicketStatus enum**: `Available` | `Booked`

---

### Booking

Represents a confirmed purchase grouping one or more tickets.

| Field      | Type           | Constraints                           |
|------------|----------------|---------------------------------------|
| Id         | int            | PK, auto-increment                    |
| UserId     | string         | required, max 200 chars               |
| EventId    | int            | FK → Event.Id, required               |
| TotalPrice | decimal        | required, precision(10,2)             |
| Status     | BookingStatus  | required, default = Confirmed         |
| CreatedAt  | DateTimeOffset | required, set at creation time        |

**BookingStatus enum**: `Confirmed`

---

## Relationships

```
Venue       1 ──── * Event
Performer   1 ──── * Event
Event       1 ──── * Ticket
Event       1 ──── * Booking
Booking     1 ──── * Ticket   (Ticket.BookingId FK)
```

- A `Venue` hosts many `Event`s.
- A `Performer` appears at many `Event`s.
- An `Event` has many `Ticket`s (one per seat, generated at event creation).
- A `Booking` covers one or more `Ticket`s from a single `Event`.
- A `Ticket` belongs to at most one `Booking` (nullable `BookingId`).

---

## State Transitions

**Ticket**
```
Available ──(booking transaction)──► Booked
```
- Transition is one-way in step 1. No cancellation, no return to Available.

**Booking**
```
(created) ──► Confirmed
```
- Bookings are created directly in `Confirmed` state. No intermediate states in step 1.

---

## Recommended Indexes

| Table   | Index columns              | Purpose                                   |
|---------|----------------------------|-------------------------------------------|
| Event   | (EventDate)                | ORDER BY and date-range filtering in search|
| Event   | (Name)                     | Keyword search on event name              |
| Ticket  | (EventId, Status)          | Load available tickets for an event       |
| Ticket  | (BookingId)                | Navigation from Booking to its Tickets    |

---

## Minimum Seed Dataset

| Entity     | Count | Sample values                                                |
|------------|-------|--------------------------------------------------------------|
| Venue      | 1     | "The Grand Arena", "1 Arena Drive, Springfield", capacity 500|
| Performer  | 1     | "The Headliners", "Chart-topping rock band"                  |
| Event      | 3     | Dates in 2026-Q3, all at the same venue and performer        |
| Ticket     | ~20/event | Sections A–D, rows 1–5, seats 1–4, prices $50–$150      |
