# Contract: Create Booking

**Endpoint**: `POST /bookings/{eventId}`
**Controller**: `BookingsController`
**Action**: `Create`

## Request

| Parameter | Location | Type   | Required | Description                                    |
|-----------|----------|--------|----------|------------------------------------------------|
| eventId   | Path     | int    | Yes      | The event the tickets belong to                |
| userId    | Body     | string | Yes      | Caller-supplied user identifier (not validated)|
| ticketIds | Body     | int[]  | Yes      | One or more ticket IDs to book (non-empty)     |

```json
{
  "userId": "user-abc123",
  "ticketIds": [5, 6, 7]
}
```

## Response: 200 OK — Booking Created

All requested tickets were `Available` and have been booked in a single transaction.

```json
{
  "bookingId": 42,
  "status": "Confirmed",
  "totalPrice": 225.00,
  "ticketCount": 3
}
```

## Response: 409 Conflict — Ticket(s) Not Available

One or more of the requested tickets were not in `Available` status. **No tickets are booked** — the operation is all-or-nothing.

```json
{
  "title": "One or more tickets are not available",
  "conflictingTicketIds": [6]
}
```

`conflictingTicketIds` contains the IDs that were not found as `Available`, enabling the caller to identify exactly which seat caused the conflict.

## Response: 400 Bad Request — Invalid Input

Returned when `ticketIds` is null or empty.

```json
{
  "title": "ticketIds must contain at least one ticket"
}
```

## Notes

- All-or-nothing: either every ticket in the request is booked, or none are.
- `userId` is stored as supplied; no validation against an identity system in this phase.
- No authentication required.
