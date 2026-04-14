namespace Ecommerce.Application.Common.Models;

public record PaginatedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
) where T : class;
