namespace Ecommerce.Application.Features.Products.DTOs;

public record ProductFilterDto(
    Guid? CategoryId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null
);
