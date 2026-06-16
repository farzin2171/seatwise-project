# Contract: Get Event Detail

**Endpoint**: `GET /events/{id}`
**Controller**: `EventsController`
**Action**: `GetById`

## Request

| Parameter | Location | Type | Required | Description                 |
|-----------|----------|------|----------|-----------------------------|
| id        | Path     | int  | Yes      | Identifier of the event     |

## Response: 200 OK

Returns the event with its venue, performer, and full ticket list.

```json
{
  "id": 1,
  "name": "Summer Rock Night",
  "description": "An electrifying outdoor rock concert.",
  "eventDate": "2026-08-15T20:00:00+00:00",
  "venue": {
    "id": 1,
    "name": "The Grand Arena",
    "address": "1 Arena Drive, Springfield"
  },
  "performer": {
    "id": 1,
    "name": "The Headliners",
    "description": "Chart-topping rock band"
  },
  "tickets": [
    {
      "id": 1,
      "section": "A",
      "row": "1",
      "seatNumber": "5",
      "price": 75.00,
      "status": "Available"
    },
    {
      "id": 2,
      "section": "A",
      "row": "1",
      "seatNumber": "6",
      "price": 75.00,
      "status": "Booked"
    }
  ]
}
```

## Response: 404 Not Found

Returned when no event exists with the given `id`.

```json
{
  "title": "Not Found",
  "status": 404
}
```

## Notes

- All tickets for the event are returned regardless of status. Callers filter for available seats if needed.
- No authentication required.
