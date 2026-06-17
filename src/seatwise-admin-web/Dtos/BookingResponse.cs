namespace seatwise_admin_web.Dtos;

public record BookingResponse(int BookingId, string Status, decimal TotalPrice, int TicketCount);
