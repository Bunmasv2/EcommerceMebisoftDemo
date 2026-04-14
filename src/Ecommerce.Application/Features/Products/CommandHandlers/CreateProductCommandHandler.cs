using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Products.Commands;
using Ecommerce.Application.Features.Products.DTOs;
using Ecommerce.Domain.Entities;
using MediatR;

namespace Ecommerce.Application.Features.Products.CommandHandlers;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CreateProductCommandHandler(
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

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Kiểm tra quyền Admin
        if (!_currentUser.IsAdmin)
        {
            throw new UnauthorizedAccessException("Bạn không có quyền tạo sản phẩm. Chỉ Admin mới có thể tạo sản phẩm.");
        }

        // Kiểm tra danh mục tồn tại (sửa bug: trước đây kiểm tra trên productRepository)
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category is null)
        {
            throw new KeyNotFoundException($"Danh mục với ID {request.CategoryId} không tồn tại.");
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId,
            IsDeleted = false,
            DeletedAt = null
        };

        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.CategoryId,
            category.Name,
            product.IsDeleted
        );
    }
}
