# Contract: Search Events

**Endpoint**: `GET /events/search`
**Controller**: `EventsController`
**Action**: `Search`

## Request

All parameters are optional. Omitting all parameters returns the first page of all upcoming events.

| Parameter | Location | Type     | Default | Description                                        |
|-----------|----------|----------|---------|----------------------------------------------------|
| keyword   | Query    | string   | null    | Matched against event name and description (case-insensitive contains) |
| startDate | Query    | ISO 8601 | null    | Inclusive lower bound on EventDate                 |
| endDate   | Query    | ISO 8601 | null    | Inclusive upper bound on EventDate                 |
| page      | Query    | int      | 1       | 1-based page number                                |
| pageSize  | Query    | int      | 20      | Results per page (max 100)                         |

## Response: 200 OK

Always returns 200 — an empty result is not an error.

```json
{
  "page": 1,
  "pageSize": 20,
  "totalCount": 3,
  "items": [
    {
      "id": 1,
      "name": "Summer Rock Night",
      "description": "An electrifying outdoor rock concert.",
      "eventDate": "2026-08-15T20:00:00+00:00",
      "venueName": "The Grand Arena",
      "performerName": "The Headliners",
      "availableTicketCount": 18
    },
    {
      "id": 2,
      "name": "Autumn Jazz Evening",
      "description": "A smooth jazz night under the stars.",
      "eventDate": "2026-09-20T19:00:00+00:00",
      "venueName": "The Grand Arena",
      "performerName": "The Headliners",
      "availableTicketCount": 20
    }
  ]
}
```

Empty result (no matches):

```json
{
  "page": 1,
  "pageSize": 20,
  "totalCount": 0,
  "items": []
}
```

## Notes

- Results are ordered by `EventDate` ascending.
- `availableTicketCount` is the count of tickets with `Status = Available` at query time.
- No authentication required.
