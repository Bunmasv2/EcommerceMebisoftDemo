using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Products.DTOs;
using Ecommerce.Application.Features.Products.Queries;
using MediatR;

namespace Ecommerce.Application.Features.Products.QueryHandlers;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdWithCategoryAsync(request.Id, cancellationToken);

        if (product is null || product.IsDeleted)
        {
            throw new KeyNotFoundException($"Sản phẩm với ID {request.Id} không tồn tại.");
        }

        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.CategoryId,
            product.Category.Name,
            product.IsDeleted
        );
    }
}
