using seatwise_admin_web.Dtos;

namespace seatwise_admin_web.Services;

public interface IBookingService
{
    Task<(BookingResponse? booking, int[]? conflictingIds)> CreateAsync(int eventId, BookingRequest request);
}
