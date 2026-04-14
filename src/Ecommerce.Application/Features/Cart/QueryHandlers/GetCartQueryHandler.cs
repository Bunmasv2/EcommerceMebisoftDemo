using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Cart.DTOs;
using Ecommerce.Application.Features.Cart.Queries;
using MediatR;

namespace Ecommerce.Application.Features.Cart.QueryHandlers;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto>
{
    private readonly ICartRepository _cartRepository;
    private readonly ICurrentUser _currentUser;

    public GetCartQueryHandler(ICartRepository cartRepository, ICurrentUser currentUser)
    {
        _cartRepository = cartRepository;
        _currentUser = currentUser;
    }

    public async Task<CartDto> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        Ecommerce.Domain.Entities.Cart? cart = null;

        if (_currentUser.IsAuthenticated && _currentUser.UserId.HasValue)
        {
            cart = await _cartRepository.GetCartByUserIdAsync(_currentUser.UserId.Value, cancellationToken);
        }

        if (cart == null)
        {
            return new CartDto(Guid.Empty, _currentUser.UserId, new List<CartItemDto>());
        }

        var items = cart.Items.Select(i => new CartItemDto(
            Id: i.Id,
            ProductId: i.ProductId,
            ProductName: i.Product?.Name ?? "Sản phẩm không còn tồn tại",
            ProductImage: "",
            UnitPrice: i.Product?.Price ?? 0m,
            Quantity: i.Quantity,
            TotalPrice: (i.Product?.Price ?? 0m) * i.Quantity
        )).ToList();

        return new CartDto(cart.Id, cart.UserId, items);
    }
}
