namespace seatwise_admin_web.Dtos;

public record EventSummaryDto(
    int Id,
    string Name,
    string Description,
    DateTimeOffset EventDate,
    string VenueName,
    string PerformerName,
    int AvailableTicketCount);
