using Ecommerce.Application.Features.Cart.DTOs;
using MediatR;

namespace Ecommerce.Application.Features.Cart.Commands;

public record UpdateCartItemCommand(Guid ItemId, int Quantity) : IRequest<CartDto>;
