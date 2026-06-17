namespace seatwise_admin_web.Dtos;

public record VenueInfo(int Id, string Name, string Address);
public record PerformerInfo(int Id, string Name, string Description);

public record EventDetailDto(
    int Id,
    string Name,
    string Description,
    DateTimeOffset EventDate,
    VenueInfo Venue,
    PerformerInfo Performer,
    List<TicketDto> Tickets);
