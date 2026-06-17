using seatwise_admin_web.Dtos;

namespace seatwise_admin_web.Services;

public interface IEventService
{
    Task<EventDetailDto?> GetByIdAsync(int id);
    Task<PagedResult<EventSummaryDto>> SearchAsync(string? keyword, DateTimeOffset? startDate, DateTimeOffset? endDate, int page, int pageSize);
}
