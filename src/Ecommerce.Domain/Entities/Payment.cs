using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty; // "COD" | "VNPay" | "Momo"

    public Order Order { get; set; } = null!;
}
