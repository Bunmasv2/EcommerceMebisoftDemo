using Ecommerce.Application.Features.Cart.DTOs;
using MediatR;

namespace Ecommerce.Application.Features.Cart.Commands;

public record AddToCartCommand(Guid ProductId, int Quantity) : IRequest<CartDto>;
