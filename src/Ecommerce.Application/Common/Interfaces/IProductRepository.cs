using System.Linq.Expressions;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Common.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IReadOnlyList<Product>> GetProductsWithCategoryAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetByIdWithCategoryAsync(Guid id, CancellationToken cancellationToken = default);
}
