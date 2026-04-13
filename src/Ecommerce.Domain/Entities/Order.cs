using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class Order : BaseEntity
{
    public Guid UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public string? AppliedCouponCode { get; set; }
    public string Status { get; set; } = "Pending"; // "Pending" | "Paid" | "Shipped" | "Cancelled"

    public User User { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = [];
    public ICollection<OrderStatusHistory> StatusHistories { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
    public ICollection<CouponUsage> CouponUsages { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
