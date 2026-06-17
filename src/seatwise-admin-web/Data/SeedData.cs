using Microsoft.EntityFrameworkCore;
using seatwise_admin_web.Domain;

namespace seatwise_admin_web.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Venues.CountAsync() > 0)
            return;

        var venue = new Venue
        {
            Name = "The Grand Arena",
            Address = "1 Arena Drive, Springfield",
            Capacity = 500
        };

        var performer = new Performer
        {
            Name = "The Headliners",
            Description = "Chart-topping rock band"
        };

        await context.Venues.AddAsync(venue);
        await context.Performers.AddAsync(performer);
        await context.SaveChangesAsync();

        var events = new[]
        {
            new Event { Name = "Summer Rock Fest", Description = "An electrifying summer rock festival featuring The Headliners.", EventDate = new DateTimeOffset(2026, 7, 15, 19, 0, 0, TimeSpan.Zero), VenueId = venue.Id, PerformerId = performer.Id },
            new Event { Name = "August Night Out",  Description = "A warm August evening of rock classics.",                      EventDate = new DateTimeOffset(2026, 8, 20, 20, 0, 0, TimeSpan.Zero), VenueId = venue.Id, PerformerId = performer.Id },
            new Event { Name = "End of Summer Bash", Description = "Close out the summer season with a bang.",                   EventDate = new DateTimeOffset(2026, 9, 10, 18, 30, 0, TimeSpan.Zero), VenueId = venue.Id, PerformerId = performer.Id }
        };

        await context.Events.AddRangeAsync(events);
        await context.SaveChangesAsync();

        var tickets = new List<Ticket>();
        var sections = new[] { "A", "B", "C", "D" };
        var prices = new Dictionary<string, decimal> { ["A"] = 150m, ["B"] = 100m, ["C"] = 75m, ["D"] = 50m };

        foreach (var evt in events)
        {
            foreach (var section in sections)
            {
                for (int row = 1; row <= 2; row++)
                {
                    for (int seat = 1; seat <= 3; seat++)
                    {
                        tickets.Add(new Ticket
                        {
                            EventId = evt.Id,
                            Section = section,
                            Row = row.ToString(),
                            SeatNumber = seat.ToString(),
                            Price = prices[section],
                            Status = TicketStatus.Available
                        });
                    }
                }
            }
        }

        await context.Tickets.AddRangeAsync(tickets);
        await context.SaveChangesAsync();
    }
}
