using Microsoft.EntityFrameworkCore;
using seatwise_admin_web.Data;
using seatwise_admin_web.Dtos;

namespace seatwise_admin_web.Services;

public class EventService(AppDbContext db) : IEventService
{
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
