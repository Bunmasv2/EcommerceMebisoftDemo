using MediatR;
using Ecommerce.Application.Features.Products.DTOs;

namespace Ecommerce.Application.Features.Products.Commands;

public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int Stock,
    Guid CategoryId
) : IRequest<ProductDto>;
