using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class PointTransaction : BaseEntity
{
    public Guid UserId { get; set; }
    public int Points { get; set; }
    public string TransactionType { get; set; } = string.Empty; // "Earn" | "Redeem"
    public string Reason { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}
