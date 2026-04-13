using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // "User" | "Admin"
    public int LoyaltyPoints { get; set; }
    public int TotalAccumulatedPoints { get; set; }
    public string Rank { get; set; } = string.Empty;

    public Cart? Cart { get; set; }
    public ICollection<Order> Orders { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<CouponUsage> CouponUsages { get; set; } = [];
    public ICollection<PointTransaction> PointTransactions { get; set; } = [];
}
