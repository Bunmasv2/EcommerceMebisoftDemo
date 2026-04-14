using Ecommerce.Application.Features.Cart.DTOs;
using MediatR;

namespace Ecommerce.Application.Features.Cart.Queries;

public record GetCartQuery : IRequest<CartDto>;
