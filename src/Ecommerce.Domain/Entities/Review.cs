using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class Review : BaseEntity
{
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    public Guid ProductId { get; set; }

    public Order Order { get; set; } = null!;
    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
