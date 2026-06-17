# Tasks: Event Browsing & Simple Booking

**Input**: Design documents from `specs/001-event-browsing-booking/`
**Prerequisites**: plan.md, spec.md, data-model.md, research.md, contracts/, quickstart.md

**Tests**: Not generated — the spec does not request a TDD approach. Verification is manual via `curl` per quickstart.md.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on other incomplete tasks in the same group)
- **[Story]**: Which user story this task belongs to (US1, US2, US3)
- Exact file paths are included in all task descriptions

## Path Conventions

All new source files are created inside `src/seatwise-admin-web/`.

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Wire up the two capabilities the existing project lacks — EF Core packages and MVC controller registration — before any feature work begins.

- [x] T001 Add NuGet packages `Microsoft.EntityFrameworkCore.Sqlite 10.0.9` and `Microsoft.EntityFrameworkCore.Tools 10.0.9` to `src/seatwise-admin-web/seatwise-admin-web.csproj`
- [x] T002 Register MVC controllers with `AddControllers()` (including `JsonStringEnumConverter`) and add `app.MapControllers()` after `app.MapRazorPages()` in `src/seatwise-admin-web/Program.cs`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: All domain entities, EF Core configurations, AppDbContext, seed data, and the initial migration. Every user story depends on this phase being complete.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

### Domain Entities

- [x] T003 [P] Create `TicketStatus` enum (`Available`, `Booked`) in `src/seatwise-admin-web/Domain/TicketStatus.cs`
- [x] T004 [P] Create `BookingStatus` enum (`Confirmed`) in `src/seatwise-admin-web/Domain/BookingStatus.cs`
- [x] T005 [P] Create `Venue` entity (Id int PK, Name string, Address string, Capacity int, navigation collection Events) in `src/seatwise-admin-web/Domain/Venue.cs`
- [x] T006 [P] Create `Performer` entity (Id int PK, Name string, Description string, navigation collection Events) in `src/seatwise-admin-web/Domain/Performer.cs`
- [x] T007 [P] Create `Event` entity (Id int PK, Name string, Description string, EventDate DateTimeOffset, VenueId int FK, PerformerId int FK, navigation to Venue/Performer/Tickets/Bookings) in `src/seatwise-admin-web/Domain/Event.cs`
- [x] T008 [P] Create `Ticket` entity (Id int PK, EventId int FK, Section string, Row string, SeatNumber string, Price decimal, Status TicketStatus, BookingId int? nullable FK, navigation to Event/Booking) in `src/seatwise-admin-web/Domain/Ticket.cs`
- [x] T009 [P] Create `Booking` entity (Id int PK, UserId string, EventId int FK, TotalPrice decimal, Status BookingStatus, CreatedAt DateTimeOffset, navigation to Event/Tickets collection) in `src/seatwise-admin-web/Domain/Booking.cs`

### EF Core Configurations

- [x] T010 [P] Create `VenueConfiguration` (Name max 200, Address max 500, Capacity required) in `src/seatwise-admin-web/Data/Configurations/VenueConfiguration.cs`
- [x] T011 [P] Create `PerformerConfiguration` (Name max 200, Description max 1000) in `src/seatwise-admin-web/Data/Configurations/PerformerConfiguration.cs`
- [x] T012 [P] Create `EventConfiguration` (Name max 200, Description max 2000, FK constraints, index on EventDate, index on Name) in `src/seatwise-admin-web/Data/Configurations/EventConfiguration.cs`
- [x] T013 [P] Create `TicketConfiguration` (Section max 50, Row max 10, SeatNumber max 10, Price precision(10,2) default 0, Status default Available, composite index on (EventId, Status), index on BookingId) in `src/seatwise-admin-web/Data/Configurations/TicketConfiguration.cs`
- [x] T014 [P] Create `BookingConfiguration` (UserId max 200, TotalPrice precision(10,2), FK to Event required) in `src/seatwise-admin-web/Data/Configurations/BookingConfiguration.cs`

### AppDbContext and Registration

- [x] T015 Create `AppDbContext` with `DbSet<Venue>`, `DbSet<Performer>`, `DbSet<Event>`, `DbSet<Ticket>`, `DbSet<Booking>` applying all five `IEntityTypeConfiguration` classes in `src/seatwise-admin-web/Data/AppDbContext.cs`
- [x] T016 Register `AppDbContext` with SQLite (`Data Source=seatwise.db`) via `builder.Services.AddDbContext<AppDbContext>(...)` in `src/seatwise-admin-web/Program.cs`

### Seed Data and Startup Wiring

- [x] T017 Create `SeedData` class with a static async method that inserts 1 Venue ("The Grand Arena"), 1 Performer ("The Headliners"), 3 Events with 2026-Q3 dates, and ~20 Tickets per event (sections A–D, rows 1–5, seats 1–4, prices $50–$150, all Available) in `src/seatwise-admin-web/Data/SeedData.cs`
- [x] T018 Wire `await context.Database.MigrateAsync()` then `await SeedData.SeedAsync(context)` (guarded by checking Venue row count) before `app.Run()` in `src/seatwise-admin-web/Program.cs`

### Database Migration

- [x] T019 Generate EF Core migration by running `dotnet ef migrations add InitialSchema --project src/seatwise-admin-web` (creates files under `src/seatwise-admin-web/Migrations/`)
- [x] T020 Apply migration by running `dotnet ef database update --project src/seatwise-admin-web` to create `seatwise.db`

**Checkpoint**: Run `dotnet run --project src/seatwise-admin-web` and confirm the application starts without errors, `seatwise.db` is created, and seed data is applied on first launch.

---

## Phase 3: User Story 1 — View Event Details (Priority: P1) 🎯 MVP

**Goal**: `GET /events/{id}` returns a single event with its venue, performer, and full ticket list (all seats with their current status).

**Independent Test**: `curl -k https://localhost:5002/events/1` returns the event name, date, venue name and address, performer name, and all ~20 tickets each showing section, row, seat number, price, and status. `curl -k https://localhost:5002/events/999` returns 404.

### Implementation

- [x] T021 [P] [US1] Create `EventDetailDto` with nested `VenueInfo` and `PerformerInfo` records and a `List<TicketDto>` matching the `GET /events/{id}` 200 response shape in `src/seatwise-admin-web/Dtos/EventDetailDto.cs`
- [x] T022 [P] [US1] Create `TicketDto` (Id, Section, Row, SeatNumber, Price, Status as string) matching the tickets array in the `GET /events/{id}` contract in `src/seatwise-admin-web/Dtos/TicketDto.cs`
- [x] T023 [US1] Create `IEventService` interface with `Task<EventDetailDto?> GetByIdAsync(int id)` in `src/seatwise-admin-web/Services/IEventService.cs`
- [x] T024 [US1] Implement `EventService.GetByIdAsync` — query AppDbContext with `.Include(Venue).Include(Performer).Include(Tickets)`, project to `EventDetailDto`, return null if not found in `src/seatwise-admin-web/Services/EventService.cs`
- [x] T025 [US1] Register `IEventService`/`EventService` as scoped via `builder.Services.AddScoped<IEventService, EventService>()` in `src/seatwise-admin-web/Program.cs`
- [x] T026 [US1] Create `EventsController` with `[ApiController]`, `[Route("[controller]")]`, and a `GetById([FromRoute] int id)` action that returns 200 with `EventDetailDto` or `NotFound()` in `src/seatwise-admin-web/Controllers/EventsController.cs`

**Checkpoint**: `GET /events/1` returns full event detail including venue, performer, and all tickets. `GET /events/999` returns 404. App restarts cleanly with data intact.

---

## Phase 4: User Story 2 — Search Events (Priority: P2)

**Goal**: `GET /events/search` accepts optional `keyword`, `startDate`, `endDate`, `page`, and `pageSize`; returns a paged result ordered by event date ascending. An empty match returns `{ items: [], totalCount: 0 }` — never an error.

**Independent Test**: `curl -k "https://localhost:5002/events/search?keyword=rock"` returns matching events. No filters returns all events paged. A non-matching keyword returns an empty result with status 200.

### Implementation

- [x] T027 [P] [US2] Create `EventSummaryDto` (Id, Name, Description, EventDate, VenueName, PerformerName, AvailableTicketCount) matching the `GET /events/search` items shape in `src/seatwise-admin-web/Dtos/EventSummaryDto.cs`
- [x] T028 [P] [US2] Create `PagedResult<T>` (Page, PageSize, TotalCount, Items) in `src/seatwise-admin-web/Dtos/PagedResult.cs`
- [x] T029 [US2] Add `Task<PagedResult<EventSummaryDto>> SearchAsync(string? keyword, DateTimeOffset? startDate, DateTimeOffset? endDate, int page, int pageSize)` to `IEventService` in `src/seatwise-admin-web/Services/IEventService.cs`
- [x] T030 [US2] Implement `EventService.SearchAsync` — apply case-insensitive keyword contains filter on Name and Description, apply inclusive date-range filter, order by EventDate ascending, compute TotalCount, skip/take for pagination, project available ticket count per event in `src/seatwise-admin-web/Services/EventService.cs`
- [x] T031 [US2] Add `Search([FromQuery] string? keyword, [FromQuery] DateTimeOffset? startDate, [FromQuery] DateTimeOffset? endDate, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)` action to `EventsController` — always returns 200 with `PagedResult<EventSummaryDto>` in `src/seatwise-admin-web/Controllers/EventsController.cs`

**Checkpoint**: Keyword filter, date-range filter, and no-filter searches all return correct paged results. An unmatched search returns `{ items: [], totalCount: 0 }` with HTTP 200.

---

## Phase 5: User Story 3 — Book Tickets (Priority: P3)

**Goal**: `POST /bookings/{eventId}` atomically reserves one or more available tickets in a single transaction, returning a booking ID on success or a 409 with `conflictingTicketIds` if any ticket is unavailable.

**Independent Test**: Book tickets 1 and 2 → receive `bookingId`. Repeat the same request → receive 409 with `conflictingTicketIds: [1, 2]`. A mixed request (one available, one already booked) → 409 with no tickets booked.

### Implementation

- [ ] T032 [P] [US3] Create `BookingRequest` DTO (UserId string required, TicketIds int[] required non-empty) in `src/seatwise-admin-web/Dtos/BookingRequest.cs`
- [ ] T033 [P] [US3] Create `BookingResponse` DTO (BookingId, Status string, TotalPrice decimal, TicketCount int) in `src/seatwise-admin-web/Dtos/BookingResponse.cs`
- [ ] T034 [US3] Create `IBookingService` with `Task<(BookingResponse? booking, int[]? conflictingIds)> CreateAsync(int eventId, BookingRequest request)` in `src/seatwise-admin-web/Services/IBookingService.cs`
- [ ] T035 [US3] Implement `BookingService.CreateAsync` — open a transaction with `BeginTransactionAsync`, query tickets `WHERE Status = Available AND Id IN (ticketIds)`, compare returned count to requested count (on mismatch compute conflicting IDs as the set difference and return them without booking), otherwise create a `Booking` record with TotalPrice and CreatedAt, set each ticket's `Status = Booked` and `BookingId`, `SaveChangesAsync`, commit transaction in `src/seatwise-admin-web/Services/BookingService.cs`
- [ ] T036 [US3] Register `IBookingService`/`BookingService` as scoped via `builder.Services.AddScoped<IBookingService, BookingService>()` in `src/seatwise-admin-web/Program.cs`
- [ ] T037 [US3] Create `BookingsController` with `[ApiController]` and `Create([FromRoute] int eventId, [FromBody] BookingRequest request)` action — return 400 if `ticketIds` is null or empty, 409 with `{ title, conflictingTicketIds }` on conflict, 200 with `BookingResponse` on success in `src/seatwise-admin-web/Controllers/BookingsController.cs`

**Checkpoint**: All four booking scenarios from spec work — successful booking, single-conflict rejection, mixed-ticket rejection (none booked), and double-booking prevention (second attempt returns 409).

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: End-to-end validation of all three capabilities and non-functional requirements (persistence, concurrency safety).

- [ ] T038 Run all quickstart.md scenarios in order: view event detail, keyword search, date-range search, no-filter search, book tickets, verify 409 on repeat booking
- [ ] T039 [P] Verify data persists across restart — book tickets, stop the app (`Ctrl+C`), restart with `dotnet run`, re-fetch event detail and confirm booked tickets still show `Booked` status
- [ ] T040 [P] Verify double-booking prevention — book tickets 1 and 2, then attempt to book ticket 1 alone and confirm the response is 409 Conflict with `conflictingTicketIds: [1]`

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — start immediately
- **Foundational (Phase 2)**: Depends on Phase 1 — **BLOCKS all user stories**
- **User Story 1 (Phase 3)**: Depends on Phase 2 completion
- **User Story 2 (Phase 4)**: Depends on Phase 2 completion; extends `IEventService` and `EventsController` from US1, so implement US1 first
- **User Story 3 (Phase 5)**: Depends on Phase 2 completion; independent of US1 and US2 (separate controller and service)
- **Polish (Phase 6)**: Depends on all user stories being complete

### User Story Dependencies

- **US1 (P1)**: Requires Phase 2 complete. No dependency on other user stories.
- **US2 (P2)**: Requires Phase 2 complete. Extends US1 service and controller — implement after US1.
- **US3 (P3)**: Requires Phase 2 complete. Fully independent of US1 and US2.

### Within Phase 2

```
T003–T009 (domain entities)  → all parallel with each other
      ↓
T010–T014 (EF configurations) → all parallel with each other
      ↓
T015 (AppDbContext)
      ↓
T016 + T017 (registration, seed class) → parallel with each other
      ↓
T018 (startup wiring)
      ↓
T019 (generate migration) → T020 (apply migration)
```

### Parallel Opportunities

```
# Phase 2 — domain entities (all at once):
T003 + T004 + T005 + T006 + T007 + T008 + T009

# Phase 2 — EF configurations (all at once, after entities):
T010 + T011 + T012 + T013 + T014

# Phase 2 — after AppDbContext (T015):
T016 + T017

# Phase 3 — US1 DTOs:
T021 + T022

# Phase 4 — US2 DTOs:
T027 + T028

# Phase 5 — US3 DTOs:
T032 + T033

# Phase 6 — verification:
T039 + T040
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: `curl -k https://localhost:5002/events/1`
5. Demo if ready

### Incremental Delivery

1. Setup + Foundational → app starts, seed data applied
2. User Story 1 → event detail works → **Demo (MVP!)**
3. User Story 2 → search works → Demo
4. User Story 3 → booking works → Demo
5. Polish → all quickstart.md scenarios verified

### Parallel Team Strategy

With multiple developers (after Phase 2 is complete):

- Developer A: User Story 1 (Phase 3)
- Developer B: User Story 3 (Phase 5) — fully independent
- User Story 2 (Phase 4): after US1 merges (extends the same service and controller)

---

## Notes

- [P] tasks target different files and have no dependencies on other incomplete tasks in the same execution group
- No automated tests — verification is manual via `curl` per quickstart.md
- SQLite serialized writes provide double-booking safety without explicit row locks; the transaction + status-filter approach in `BookingService` is sufficient per research.md
- Files under `src/seatwise-admin-web/Migrations/` are EF Core generated output — do not hand-edit
- Reset to seed state: `Remove-Item src/seatwise-admin-web/seatwise.db`, then `dotnet run --project src/seatwise-admin-web`
