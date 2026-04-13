using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class ProductImage : BaseEntity
{
    public Guid ProductId { get; set; }
    public string Url { get; set; } = string.Empty;
    public bool IsMain { get; set; }

    public Product Product { get; set; } = null!;
}
