# Research: Event Browsing & Simple Booking

**Feature**: 001-event-browsing-booking
**Date**: 2026-06-16

## Dependency Versions

**Decision**: Use `Microsoft.EntityFrameworkCore.Sqlite` 10.0.9 and `Microsoft.EntityFrameworkCore.Tools` 10.0.9.

**Rationale**: Matches the versions already used by `seatwise-identity` in the same solution, avoiding version-conflict surprises in shared build tooling.

**Alternatives considered**: EF Core preview packages — rejected; stability matters more than preview features for this learning sample.

---

## EF Core Code-First Migrations

**Decision**: Use EF Core code-first migrations with a dedicated `AppDbContext` in `Data/AppDbContext.cs`. Migrations are generated with `dotnet ef migrations add InitialSchema --project src/seatwise-admin-web` and applied with `dotnet ef database update`.

**Rationale**: Standard for schema evolution in .NET; produces a reproducible schema from the domain model and integrates cleanly with the SQLite provider. The identity project in the same solution already follows this pattern.

**Alternatives considered**: Raw SQL schema scripts — rejected; they lose EF migration tracking and require manual synchronization with the model.

---

## Concurrency: Preventing Double-Booking

**Decision**: Transaction + status-filter query. Within a `BeginTransactionAsync` block, load requested tickets `WHERE Status = Available AND Id IN (ticketIds)`. If the returned count is less than the requested count, some tickets are already booked — return a conflict identifying which IDs were missing (not found as Available). If counts match, create the `Booking` record, set each ticket's `Status = Booked` and `BookingId`, save, and commit.

**Rationale**: SQLite uses database-level exclusive write locks, so concurrent writes serialize naturally. The status-filter acts as an optimistic check — the commit only succeeds if every ticket was still `Available` at query time. No explicit row-version column or timestamp is needed at this scale.

**Alternatives considered**:
- Pessimistic locking (`SELECT FOR UPDATE`) — not supported by the SQLite EF provider.
- In-process `ConcurrentDictionary` lock — fragile under multi-process deployments; out of scope.
- Redis distributed lock — explicitly out of scope for step 1.

---

## API Controller Registration

**Decision**: Add `builder.Services.AddControllers()` and `app.MapControllers()` to `Program.cs`.

**Rationale**: The existing `Program.cs` only calls `AddRazorPages()`. MVC API controllers require `AddControllers()` to be registered. `app.MapControllers()` must be added after `app.MapRazorPages()`.

**Authorization note**: `MapRazorPages().RequireAuthorization()` applies only to Razor Pages routes. `MapControllers()` is added without `RequireAuthorization()`, so API endpoints are accessible without authentication — matching the spec's deferred-auth decision.

---

## JSON Serialization

**Decision**: Use the default `System.Text.Json` serializer. Configure `JsonStringEnumConverter` so enum values (`Available`, `Booked`, `Confirmed`) serialize as strings rather than integers.

**Rationale**: Default serializer is fully capable for this use case; enum-as-string is the REST API convention and makes responses human-readable without extra tooling.

**Alternatives considered**: Newtonsoft.Json — rejected; no existing dependency, and `System.Text.Json` handles all required cases.

---

## Database File Location

**Decision**: `Data Source=seatwise.db` — the file is created in the application's working directory (the project folder during `dotnet run`).

**Rationale**: Simple and consistent with how `seatwise-identity` handles its own SQLite file. Persists across restarts as a plain file; easy to reset by deletion.

---

## Seed Data Strategy

**Decision**: On startup, apply pending migrations (`context.Database.MigrateAsync()`), then check if any `Venue` rows exist. If not, insert the full seed dataset. This runs before `app.Run()` in `Program.cs`.

**Rationale**: Idempotent — running the app multiple times does not duplicate records. Resetting is as simple as deleting `seatwise.db`.

---

## `[NEEDS CLARIFICATION]` Resolution

The original technical spec noted one outstanding item:

> *Confirm the project layout conventions from `C:\work\Applications.Apply`.*

**Resolution**: `Applications.Apply` is not accessible from this environment. The plan adopts the conventions described as defaults in the spec: `Data/`, `Domain/`, `Controllers/`, `Services/`, `Dtos/`. These are standard ASP.NET Core layered-app conventions and are fully consistent with the existing identity project structure.
