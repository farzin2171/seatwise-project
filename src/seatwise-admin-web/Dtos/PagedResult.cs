namespace seatwise_admin_web.Dtos;

public record PagedResult<T>(int Page, int PageSize, int TotalCount, List<T> Items);
