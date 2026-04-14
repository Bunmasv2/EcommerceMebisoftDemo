namespace Ecommerce.Application.Features.Cart.DTOs;
public record AddToCartRequest(
    Guid ProductId,
    int Quantity
);