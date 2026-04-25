namespace GSTRecon.Application.DTOs;

public sealed record PagedResultDto<T>(
    int PageNumber,
    int PageSize,
    int TotalCount,
    IReadOnlyCollection<T> Items);
