namespace seatwise_admin_web.Domain;

public class Event
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset EventDate { get; set; }
    public int VenueId { get; set; }
    public int PerformerId { get; set; }

    public Venue Venue { get; set; } = null!;
    public Performer Performer { get; set; } = null!;
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
