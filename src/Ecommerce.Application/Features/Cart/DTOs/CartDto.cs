namespace Ecommerce.Application.Features.Cart.DTOs;
public record CartDto(
    Guid Id,
    Guid? UserId,
    List<CartItemDto> Items
);