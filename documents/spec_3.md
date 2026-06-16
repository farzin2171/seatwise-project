# Feature Specification: Event Browsing & Simple Booking (SeatWise Step 1)

**Feature Branch:** `001-event-browsing-booking`
**Status:** Draft
**Created:** 2026-06-15
**Input:** Add very simple APIs to the SeatWise admin web application for viewing events, searching events, and booking tickets, backed by SQLite + EF Core. Modeled on the Hello Interview "Design Ticketmaster" core functional requirements (view / search / book), deliberately kept to the high-level-design slice with the deep-dive scaling work explicitly out of scope.

---

## Clarifications

### Resolved (sensible defaults taken for a learning sample)
- **Authentication:** The booking endpoint records a user identifier, but enforcement is deferred. SeatWise Identity (`src/seatwise-identity`) exists but wiring auth into these endpoints is a later feature. Booking accepts a `userId` in the request body for now.
- **Payment:** Out of scope. A booking transitions straight from creation to `Confirmed`; there is no payment processor.
- **Reservation/hold timer:** Out of scope for step 1. No Redis, no TTL locks, no reservation state. Tickets move `Available -> Booked` in a single transaction. (This is the reference's "simple booking flow" before the reserve-ticket deep dive.)
- **Concurrency:** Double-booking is prevented at the database layer via an EF Core transaction plus a conditional update (optimistic check on ticket status), not via distributed locks.

### Architecture decisions (locked)
- **API style:** JSON API endpoints exposed via **MVC API controllers** (`ControllerBase`, attribute routing) added to the existing Razor app. **No Minimal API.**
- **Application architecture:** Straightforward layered approach — controllers call injected services, services use the EF Core DbContext directly. **No CQRS** (no separate command/query stacks, no MediatR, no request/handler pipeline).

### Outstanding (confirm before / during planning)
- [NEEDS CLARIFICATION: Confirm the project layout conventions from `C:\work\Applications.Apply` — folder structure, where DbContext / services / endpoints live, DI registration patterns. Not accessible from this environment; placeholder conventions used below.]

---

## User Scenarios & Testing

### Primary User Story
A visitor opens SeatWise, searches for an upcoming event by keyword and date range, opens an event to see its details and the list of seats/tickets with availability, then books one or more available tickets. After a successful booking, the chosen tickets are no longer available to anyone else.

### Acceptance Scenarios
1. **Given** several events exist, **When** a user requests an event by its id, **Then** the system returns the event details together with its venue, performer, and the full list of tickets with their current status.
2. **Given** events exist with varied names and dates, **When** a user searches with a keyword and a start/end date and a page number, **Then** the system returns a paged list of matching events ordered by event date.
3. **Given** an event has at least one available ticket, **When** a user books one or more available tickets in a single request, **Then** the system creates a confirmed booking, marks those tickets as booked, and returns a booking id.
4. **Given** a ticket is already booked, **When** another user attempts to book that same ticket, **Then** the system rejects the booking with a clear conflict response and books none of the tickets in that request (all-or-nothing).
5. **Given** a search matches no events, **When** the user searches, **Then** the system returns an empty paged result, not an error.

### Edge Cases
- Requesting an event id that does not exist returns a not-found response.
- Booking a request that mixes available and already-booked tickets books none of them and reports which ticket caused the conflict.
- Booking an empty ticket list is rejected as a bad request.
- Search with no parameters returns the first page of all upcoming events.
- Two simultaneous bookings for the same ticket result in exactly one success and one conflict.

---

## Requirements

### Functional Requirements
- **FR-001:** System MUST return a single event by id, including its venue, performer, and all associated tickets with each ticket's status. *(Reference: `GET /events/:eventId -> Event & Venue & Performer & Ticket[]`.)*
- **FR-002:** System MUST support searching events by an optional keyword (matched against event name and description), an optional start date, an optional end date, with pagination via page number and page size. *(Reference: `GET /events/search`.)*
- **FR-003:** Search results MUST be returned as a paged collection ordered by event date ascending, and MUST return an empty page rather than an error when nothing matches.
- **FR-004:** System MUST allow booking one or more tickets for an event in a single request, identified by ticket ids, associated with a user identifier. *(Reference: `POST /bookings/:eventId`.)*
- **FR-005:** A booking MUST be atomic: either all requested tickets are booked and a booking record is created, or none are and the operation fails.
- **FR-006:** System MUST prevent double-booking — a ticket that is already booked cannot be booked again, and a booking attempt including it MUST fail with a conflict result.
- **FR-007:** On successful booking, the system MUST return a booking identifier and set the booking status to confirmed and each included ticket's status to booked.
- **FR-008:** System MUST persist all data (events, venues, performers, tickets, bookings) in a relational store across application restarts.
- **FR-009:** System MUST be able to seed a small set of sample data (at least one venue, one performer, a few events, and a set of tickets per event) so the endpoints are demonstrable without manual data entry.
- **FR-010:** When an event is created/seeded, the system MUST generate one ticket per seat defined for the event, each starting as available. *(Reference: tickets generated per seat at event creation.)*

### Out of Scope (below the line for step 1)
- Reservation/hold timers and countdown checkout.
- Payment processing.
- Distributed locks, Redis, caching, full-text search, Elasticsearch.
- Virtual waiting queue and real-time seat-map updates (SSE/WebSocket).
- Admin endpoints for creating events through the API (seed data covers this for now).
- Authentication/authorization enforcement on the endpoints.

### Key Entities
- **Event:** A live event. Attributes: id, name, description, event date/time, foreign keys to venue and performer.
- **Venue:** Physical location. Attributes: id, name, address, capacity.
- **Performer:** The act/team. Attributes: id, name, short description.
- **Ticket:** One seat for one event. Attributes: id, event id, section, row, seat number, price, status (`Available` | `Booked`), optional booking id. *(Reservation status intentionally omitted in step 1.)*
- **Booking:** A purchase grouping. Attributes: id, user id, event id, total price, status (`Confirmed`), created timestamp, and the set of tickets it covers.

---

## Technical Constraints (informing the plan, not the design)
- **Stack:** ASP.NET Core (the existing `src/seatwise-admin-web` Razor app), EF Core, SQLite provider.
- **Persistence:** Single SQLite database file; EF Core migrations used to create the schema. Shared DbContext across the three capabilities (view/search/book) — acceptable here because the data is tightly coupled and booking needs a transaction, mirroring the reference's "shared DB is the right call" note.
- **Concurrency control:** EF Core transaction wrapping the booking; ticket status updated only where status is currently `Available`, with the affected-row count verifying success before commit (optimistic concurrency). No long-running DB locks.
- **API style:** MVC API controllers (`[ApiController]`, attribute routing), not Minimal API.
- **Application architecture:** Layered, no CQRS — controllers depend on services, services depend on the DbContext. No MediatR or command/query separation.
- **Project structure:** Follow the conventions of `C:\work\Applications.Apply` once confirmed. Until then, assume: `Data/` (DbContext, configurations, seed), `Domain/` or `Models/` (entities), `Controllers/` (the three API controllers), `Services/` (booking/event/search services), `Dtos/` (request/response shapes), with the DbContext and services registered in DI at startup.

---

## Review & Acceptance Checklist
- [ ] No double-booking demonstrable under two concurrent requests for the same ticket.
- [ ] View endpoint returns event + venue + performer + tickets.
- [ ] Search supports keyword + date range + pagination and returns ordered, paged results.
- [ ] Booking is all-or-nothing and returns a booking id on success.
- [ ] Data persists across restart via SQLite + EF Core migration.
- [ ] Sample seed data lets all three endpoints be exercised immediately.
- [ ] Outstanding clarifications resolved before `/plan`.

---

## Execution Notes for Spec Kit
This document is the `/specify` output (`spec.md`). Recommended next steps:
1. Run `/clarify` to resolve the remaining outstanding item above (`Applications.Apply` conventions).
2. Run `/plan` to produce `plan.md` (EF Core model, DbContext, migration strategy, endpoint signatures, concurrency approach).
3. Run `/tasks` to generate `tasks.md` (entities -> DbContext + migration -> seed -> EventsController view action -> EventsController search action -> BookingsController create action with transaction -> concurrency test).
