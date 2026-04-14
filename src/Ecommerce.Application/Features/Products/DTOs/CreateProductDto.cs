namespace Ecommerce.Application.Features.Products.DTOs;

public record CreateProductDto(
    string Name,
    string Description,
    decimal Price,
    int Stock,
    Guid CategoryId
);
