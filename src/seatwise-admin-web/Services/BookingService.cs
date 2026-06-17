using Microsoft.EntityFrameworkCore;
using seatwise_admin_web.Data;
using seatwise_admin_web.Domain;
using seatwise_admin_web.Dtos;

namespace seatwise_admin_web.Services;

public class BookingService(AppDbContext db) : IBookingService
{
    public async Task<(BookingResponse? booking, int[]? conflictingIds)> CreateAsync(int eventId, BookingRequest request)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

        var availableTickets = await db.Tickets
            .Where(t => request.TicketIds.Contains(t.Id) && t.Status == TicketStatus.Available)
            .ToListAsync();

        if (availableTickets.Count != request.TicketIds.Length)
        {
            var availableIds = availableTickets.Select(t => t.Id).ToHashSet();
            var conflicting = request.TicketIds.Where(id => !availableIds.Contains(id)).ToArray();
            await transaction.RollbackAsync();
            return (null, conflicting);
        }

        var booking = new Booking
        {
            UserId = request.UserId,
            EventId = eventId,
            TotalPrice = availableTickets.Sum(t => t.Price),
            Status = BookingStatus.Confirmed,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        foreach (var ticket in availableTickets)
        {
            ticket.Status = TicketStatus.Booked;
            ticket.BookingId = booking.Id;
        }

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return (new BookingResponse(booking.Id, booking.Status.ToString(), booking.TotalPrice, availableTickets.Count), null);
    }
}
