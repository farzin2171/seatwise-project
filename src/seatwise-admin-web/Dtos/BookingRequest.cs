namespace seatwise_admin_web.Dtos;

public record BookingRequest(string UserId, int[] TicketIds);
