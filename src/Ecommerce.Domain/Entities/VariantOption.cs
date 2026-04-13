using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class VariantOption : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<VariantValue> VariantValues { get; set; } = [];
}
