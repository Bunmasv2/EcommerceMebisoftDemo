using MediatR;
using Ecommerce.Application.Features.Products.DTOs;
using Ecommerce.Application.Common.Models;

namespace Ecommerce.Application.Features.Products.Queries;

public record GetProductsQuery(
    int Page = 1,
    int PageSize = 10,
    Guid? CategoryId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null
) : IRequest<PaginatedResponse<ProductDto>>;
