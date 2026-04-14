using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Products.Commands;
using Ecommerce.Application.Features.Products.DTOs;
using MediatR;

namespace Ecommerce.Application.Features.Products.CommandHandlers;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public UpdateProductCommandHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        // Kiểm tra quyền Admin
        if (!_currentUser.IsAdmin)
        {
            throw new UnauthorizedAccessException("Bạn không có quyền cập nhật sản phẩm. Chỉ Admin mới có thể cập nhật sản phẩm.");
        }

        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product is null || product.IsDeleted)
        {
            throw new KeyNotFoundException($"Sản phẩm với ID {request.Id} không tồn tại.");
        }

        // Kiểm tra danh mục tồn tại nếu thay đổi (sửa bug: dùng categoryRepository)
        string categoryName = "";
        if (product.CategoryId != request.CategoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
            if (category is null)
            {
                throw new KeyNotFoundException($"Danh mục với ID {request.CategoryId} không tồn tại.");
            }
            categoryName = category.Name;
        }
        else
        {
            var category = await _categoryRepository.GetByIdAsync(product.CategoryId, cancellationToken);
            categoryName = category?.Name ?? "";
        }

        // Cập nhật thông tin sản phẩm
        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.CategoryId = request.CategoryId;

        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.CategoryId,
            categoryName,
            product.IsDeleted
        );
    }
}
