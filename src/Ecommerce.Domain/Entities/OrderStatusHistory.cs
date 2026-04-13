using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class OrderStatusHistory : BaseEntity
{
    public Guid OrderId { get; set; }
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string? ChangedByUserId { get; set; }

    public Order Order { get; set; } = null!;
}
