using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class Cart : BaseEntity
{
    public Guid? UserId { get; set; }
    public string? SessionId { get; set; }
    public string? AppliedCouponCode { get; set; }

    public User? User { get; set; }
    public ICollection<CartItem> Items { get; set; } = [];
}
