# Implementation Plan: Event Browsing & Simple Booking

**Branch**: `001-event-browsing-booking` | **Date**: 2026-06-16 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/001-event-browsing-booking/spec.md`

## Summary

Extend `seatwise-admin-web` with three API capabilities — view event detail, search events, and book tickets — backed by EF Core 10 + SQLite. A new `AppDbContext` holds the domain, MVC API controllers are added alongside the existing Razor Pages, and booking uses a transaction-wrapped status-filter query to prevent double-booking without distributed locks.

## Technical Context

**Language/Version**: C# / .NET 10.0 (`net10.0`)
**Primary Dependencies**: ASP.NET Core MVC (not yet wired — `AddControllers()` absent from `Program.cs`), `Microsoft.EntityFrameworkCore.Sqlite` 10.0.9, `Microsoft.EntityFrameworkCore.Tools` 10.0.9
**Storage**: SQLite — single `seatwise.db` file in the project directory, EF Core code-first migrations
**Testing**: No test project exists; no automated tests in this phase — manual verification via seed data + HTTP client
**Target Platform**: Local development server (Windows, .NET 10)
**Project Type**: ASP.NET Core web application — MVC API controllers added alongside existing Razor Pages
**Performance Goals**: Single-developer / demo workload; no throughput or latency targets
**Constraints**: SQLite serialized writes provide sufficient concurrency safety at this scale. No distributed locks. All booked ticket IDs handled in a single synchronous transaction.
**Scale/Scope**: Seed data only — 1 venue, 1 performer, 3–5 events, ~20 tickets per event

## Constitution Check

The project constitution is unfilled (template placeholder only). No governance gates are defined; this check passes trivially.
Re-checked post-Phase-1 design: no violations introduced.

## Project Structure

### Documentation (this feature)

```text
specs/001-event-browsing-booking/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/
│   ├── GET_events_{id}.md
│   ├── GET_events_search.md
│   └── POST_bookings.md
└── tasks.md             # Phase 2 output — created by /speckit-tasks, NOT this command
```

### Source Code

New folders and files added inside `src/seatwise-admin-web/`:

```text
src/seatwise-admin-web/
├── Controllers/
│   ├── EventsController.cs       # GET /events/{id}  and  GET /events/search
│   └── BookingsController.cs     # POST /bookings/{eventId}
├── Data/
│   ├── AppDbContext.cs
│   ├── Configurations/
│   │   ├── VenueConfiguration.cs
│   │   ├── PerformerConfiguration.cs
│   │   ├── EventConfiguration.cs
│   │   ├── TicketConfiguration.cs
│   │   └── BookingConfiguration.cs
│   └── SeedData.cs
├── Domain/
│   ├── Venue.cs
│   ├── Performer.cs
│   ├── Event.cs
│   ├── Ticket.cs
│   ├── TicketStatus.cs
│   ├── Booking.cs
│   └── BookingStatus.cs
├── Dtos/
│   ├── EventDetailDto.cs
│   ├── EventSummaryDto.cs
│   ├── TicketDto.cs
│   ├── PagedResult.cs
│   ├── BookingRequest.cs
│   └── BookingResponse.cs
├── Services/
│   ├── IEventService.cs
│   ├── EventService.cs
│   ├── IBookingService.cs
│   └── BookingService.cs
└── Migrations/                   # EF Core generated — do not edit by hand
```

**Structure Decision**: Single-project extension — all new code lives inside `seatwise-admin-web`. No new project is added to the solution.

## Complexity Tracking

No constitution violations. No additional justification required.
