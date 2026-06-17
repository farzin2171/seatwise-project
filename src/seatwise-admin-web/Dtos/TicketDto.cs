namespace seatwise_admin_web.Dtos;

public record TicketDto(
    int Id,
    string Section,
    string Row,
    string SeatNumber,
    decimal Price,
    string Status);
