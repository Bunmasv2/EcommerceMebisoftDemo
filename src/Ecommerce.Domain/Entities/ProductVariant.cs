using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class ProductVariant : BaseEntity
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal? Price { get; set; }
    public int Stock { get; set; }

    public Product? Product;
    public ICollection<VariantValue> VariantValues { get; set; } = [];
}
