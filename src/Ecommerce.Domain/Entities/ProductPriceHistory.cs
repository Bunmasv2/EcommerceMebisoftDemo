using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class ProductPriceHistory : BaseEntity
{
    public Guid ProductId { get; set; }
    public decimal OldPrice { get; set; }
    public decimal NewPrice { get; set; }

    public Product Product { get; set; } = null!;
}
