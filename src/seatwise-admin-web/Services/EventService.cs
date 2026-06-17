using Microsoft.EntityFrameworkCore;
using seatwise_admin_web.Data;
using seatwise_admin_web.Domain;
using seatwise_admin_web.Dtos;

namespace seatwise_admin_web.Services;

public class EventService(AppDbContext db) : IEventService
{
    public async Task<PagedResult<EventSummaryDto>> SearchAsync(
        string? keyword, DateTimeOffset? startDate, DateTimeOffset? endDate, int page, int pageSize)
    {
        // Keyword filter translates fine to SQL; DateTimeOffset comparisons and ORDER BY do not in EF Core SQLite,
        // so date-range filtering and sorting are applied client-side after loading.
        var query = db.Events
            .Include(e => e.Venue)
            .Include(e => e.Performer)
            .Include(e => e.Tickets)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var lower = keyword.ToLower();
            query = query.Where(e =>
                e.Name.ToLower().Contains(lower) ||
                e.Description.ToLower().Contains(lower));
        }

        var loaded = await query.ToListAsync();

        IEnumerable<Domain.Event> filtered = loaded;
        if (startDate.HasValue)
            filtered = filtered.Where(e => e.EventDate >= startDate.Value);
        if (endDate.HasValue)
            filtered = filtered.Where(e => e.EventDate <= endDate.Value);

        var allMatching = filtered.ToList();
        var totalCount = allMatching.Count;

        var items = allMatching
            .OrderBy(e => e.EventDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EventSummaryDto(
                e.Id,
                e.Name,
                e.Description,
                e.EventDate,
                e.Venue.Name,
                e.Performer.Name,
                e.Tickets.Count(t => t.Status == TicketStatus.Available)))
            .ToList();

        return new PagedResult<EventSummaryDto>(page, pageSize, totalCount, items);
    }

    public async Task<EventDetailDto?> GetByIdAsync(int id)
    {
        var ev = await db.Events
            .Include(e => e.Venue)
            .Include(e => e.Performer)
            .Include(e => e.Tickets)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (ev is null) return null;

        return new EventDetailDto(
            ev.Id,
            ev.Name,
            ev.Description,
            ev.EventDate,
            new VenueInfo(ev.Venue.Id, ev.Venue.Name, ev.Venue.Address),
            new PerformerInfo(ev.Performer.Id, ev.Performer.Name, ev.Performer.Description),
            ev.Tickets.Select(t => new TicketDto(
                t.Id,
                t.Section,
                t.Row,
                t.SeatNumber,
                t.Price,
                t.Status.ToString())).ToList());
    }
}
