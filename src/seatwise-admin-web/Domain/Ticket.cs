namespace seatwise_admin_web.Domain;

public class Ticket
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Section { get; set; } = string.Empty;
    public string Row { get; set; } = string.Empty;
    public string SeatNumber { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Available;
    public int? BookingId { get; set; }

    public Event Event { get; set; } = null!;
    public Booking? Booking { get; set; }
}
