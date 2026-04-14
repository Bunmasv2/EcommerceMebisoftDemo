using MediatR;
using Ecommerce.Application.Features.Products.DTOs;

namespace Ecommerce.Application.Features.Products.Commands;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    Guid CategoryId
) : IRequest<ProductDto>;
