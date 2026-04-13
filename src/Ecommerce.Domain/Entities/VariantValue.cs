using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class VariantValue : BaseEntity
{
    public Guid VariantOptionId { get; set; }
    public string Value { get; set; } = string.Empty;

    public VariantOption VariantOption { get; set; } = null!;
    public ICollection<ProductVariant> ProductVariants { get; set; } = [];
}
