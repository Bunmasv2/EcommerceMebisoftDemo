using Ecommerce.Domain.Common;

namespace Ecommerce.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    // Snapshot tại thời điểm đặt hàng — không thay đổi khi Product thay đổi sau này
    public decimal Price { get; set; }
    public string ProductName { get; set; } = string.Empty;

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
