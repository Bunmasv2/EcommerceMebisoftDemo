namespace Ecommerce.Application.Common.Models;

public record PaginationRequest(
    int Page = 1,
    int PageSize = 10
);
