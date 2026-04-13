using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class ProductVariant : BaseEntity
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    // Null = dùng giá của Product cha
    public decimal? Price { get; set; }
    public int Stock { get; set; }

    public Product Product { get; set; } = null!;
    public ICollection<VariantValue> VariantValues { get; set; } = [];
}
