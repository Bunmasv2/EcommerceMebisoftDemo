using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Cart.Commands;
using Ecommerce.Application.Features.Cart.DTOs;
using Ecommerce.Application.Features.Cart.Queries;
using Ecommerce.Domain.Entities;
using MediatR;

namespace Ecommerce.Application.Features.Cart.CommandHandlers;

public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand, CartDto>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IMediator _mediator;

    public AddToCartCommandHandler(
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IMediator mediator)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _mediator = mediator;
    }

    public async Task<CartDto> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null || product.IsDeleted)
            throw new KeyNotFoundException("Sản phẩm không tồn tại.");

        if (product.Stock < request.Quantity)
            throw new InvalidOperationException($"Số lượng tồn kho không đủ (Chỉ còn {product.Stock} sản phẩm).");

        var userId = _currentUser.UserId;
        Ecommerce.Domain.Entities.Cart? cart = null;

        if (!userId.HasValue)
        {
            throw new UnauthorizedAccessException("Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng.");
        }

        cart = await _cartRepository.GetCartByUserIdAsync(userId.Value, cancellationToken);

        if (cart == null)
        {
            cart = new Ecommerce.Domain.Entities.Cart
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                SessionId = null,
                Items = new List<CartItem>()
            };
            await _cartRepository.AddAsync(cart, cancellationToken);
        }

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
        if (existingItem != null)
        {
            var newQuantity = existingItem.Quantity + request.Quantity;
            if (product.Stock < newQuantity)
                throw new InvalidOperationException("Tổng số lượng trong giỏ hàng và số lượng thêm vượt quá tồn kho.");

            existingItem.Quantity = newQuantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                Id = Guid.NewGuid(),
                CartId = cart.Id,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            });
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _mediator.Send(new GetCartQuery(), cancellationToken);
    }
}
