using MediatR;
using Ecommerce.Application.Features.Products.DTOs;

namespace Ecommerce.Application.Features.Products.Queries;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
