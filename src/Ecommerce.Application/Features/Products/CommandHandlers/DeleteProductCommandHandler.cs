using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Products.Commands;
using MediatR;

namespace Ecommerce.Application.Features.Products.CommandHandlers;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public DeleteProductCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        // Kiểm tra quyền Admin
        if (!_currentUser.IsAdmin)
        {
            throw new UnauthorizedAccessException("Bạn không có quyền xóa sản phẩm. Chỉ Admin mới có thể xóa sản phẩm.");
        }

        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
        {
            throw new KeyNotFoundException($"Sản phẩm với ID {request.Id} không tồn tại.");
        }

        if (product.IsDeleted)
        {
            throw new InvalidOperationException("Sản phẩm đã bị xóa và không thể xóa lại.");
        }

        // Soft Delete: Đánh dấu sản phẩm là đã xóa
        product.IsDeleted = true;
        product.DeletedAt = DateTimeOffset.UtcNow;

        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
