using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Products.DTOs;
using Ecommerce.Application.Features.Products.Queries;
using Ecommerce.Application.Common.Models;
using MediatR;

namespace Ecommerce.Application.Features.Products.QueryHandlers;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PaginatedResponse<ProductDto>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }


    public async Task<PaginatedResponse<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var allProducts = await _productRepository.GetProductsWithCategoryAsync(cancellationToken);

        var products = allProducts.Where(p => !p.IsDeleted).ToList();

        if (request.CategoryId.HasValue)
        {
            products = products.Where(p => p.CategoryId == request.CategoryId.Value).ToList();
        }

        if (request.MinPrice.HasValue)
        {
            products = products.Where(p => p.Price >= request.MinPrice.Value).ToList();
        }

        if (request.MaxPrice.HasValue)
        {
            products = products.Where(p => p.Price <= request.MaxPrice.Value).ToList();
        }

        var totalCount = products.Count;

        var pagedProducts = products
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var productDtos = pagedProducts.Select(p => new ProductDto(
            p.Id, p.Name, p.Description, p.Price, p.Stock, p.CategoryId, p.Category.Name, p.IsDeleted
        )).ToList();

        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        return new PaginatedResponse<ProductDto>(
            Items: productDtos,
            Page: request.Page,
            PageSize: request.PageSize,
            TotalCount: totalCount,
            TotalPages: totalPages
        );
    }
}
