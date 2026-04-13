using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class Coupon : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string DiscountType { get; set; } = string.Empty; // "Percentage" | "Fixed"
    public decimal Value { get; set; }
    public decimal MinOrderValue { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int UsageLimit { get; set; }
    // byte[] vì EF Core maps rowversion → byte[] để tránh race condition khi nhiều user apply cùng lúc
    public byte[] Version { get; set; } = [];
    public int UsedCount { get; set; }
    public bool IsActive { get; set; }

    public ICollection<CouponUsage> CouponUsages { get; set; } = [];
}
