# Quickstart: Event Browsing & Simple Booking

## Prerequisites

- .NET 10 SDK installed
- EF Core CLI tools: `dotnet tool install --global dotnet-ef`

## 1. Add NuGet Packages

From the repo root:

```powershell
dotnet add src/seatwise-admin-web package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.9
dotnet add src/seatwise-admin-web package Microsoft.EntityFrameworkCore.Tools --version 10.0.9
```

## 2. Generate and Apply Migration

```powershell
dotnet ef migrations add InitialSchema --project src/seatwise-admin-web
dotnet ef database update --project src/seatwise-admin-web
```

This creates `seatwise.db` in `src/seatwise-admin-web/`. Seed data is applied automatically on first run.

## 3. Run the Application

```powershell
dotnet run --project src/seatwise-admin-web
```

Check `src/seatwise-admin-web/Properties/launchSettings.json` for the HTTPS port (typically `https://localhost:5002`).

## 4. Try the Endpoints

### View event detail

```powershell
curl -k https://localhost:5002/events/1
```

Returns the event with its venue, performer, and full ticket list.

### Search events

```powershell
# Search by keyword
curl -k "https://localhost:5002/events/search?keyword=rock"

# Filter by date range
curl -k "https://localhost:5002/events/search?startDate=2026-08-01&endDate=2026-12-31&page=1&pageSize=10"

# No filters — returns first page of all events
curl -k "https://localhost:5002/events/search"
```

### Book tickets

```powershell
curl -k -X POST https://localhost:5002/bookings/1 `
  -H "Content-Type: application/json" `
  -d '{"userId": "user-001", "ticketIds": [1, 2]}'
```

Returns `200` with a `bookingId` on success.

### Verify double-booking prevention

Run the exact same booking request again — tickets 1 and 2 are now `Booked`, so the response should be `409 Conflict` with `conflictingTicketIds`.

### Verify data persists across restart

Stop the app (`Ctrl+C`), restart with `dotnet run`, then re-fetch the event detail — the booked tickets should still show `Booked`.

## 5. Reset to Seed State

```powershell
Remove-Item src/seatwise-admin-web/seatwise.db
dotnet run --project src/seatwise-admin-web
```

Deleting the `.db` file and restarting causes migrations and seeding to run fresh.
