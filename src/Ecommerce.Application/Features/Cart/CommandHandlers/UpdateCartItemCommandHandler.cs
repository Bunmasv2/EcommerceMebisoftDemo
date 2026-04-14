using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Cart.Commands;
using Ecommerce.Application.Features.Cart.DTOs;
using Ecommerce.Application.Features.Cart.Queries;
using MediatR;

namespace Ecommerce.Application.Features.Cart.CommandHandlers;

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, CartDto>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IMediator _mediator;

    public UpdateCartItemCommandHandler(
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

    public async Task<CartDto> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (userId == null) throw new UnauthorizedAccessException("Vui lòng đăng nhập.");

        var cart = await _cartRepository.GetCartByUserIdAsync(userId.Value, cancellationToken);
        if (cart == null) throw new KeyNotFoundException("Không tìm thấy giỏ hàng.");

        var cartItem = cart.Items.FirstOrDefault(i => i.Id == request.ItemId);
        if (cartItem == null) throw new KeyNotFoundException("Item không tồn tại trong giỏ hàng.");

        if (request.Quantity <= 0)
        {
            cart.Items.Remove(cartItem);
        }
        else
        {
            var product = await _productRepository.GetByIdAsync(cartItem.ProductId, cancellationToken);
            if (product == null || product.IsDeleted)
                throw new KeyNotFoundException("Sản phẩm không tồn tại.");

            if (product.Stock < request.Quantity)
                throw new InvalidOperationException($"Số lượng tồn kho không đủ (Chỉ còn {product.Stock} sản phẩm).");

            cartItem.Quantity = request.Quantity;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _mediator.Send(new GetCartQuery(), cancellationToken);
    }
}
