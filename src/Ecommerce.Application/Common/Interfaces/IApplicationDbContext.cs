using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    IQueryable<User> Users { get; }
    IQueryable<Category> Categories { get; }
    IQueryable<Product> Products { get; }
    IQueryable<ProductImage> ProductImages { get; }
    IQueryable<ProductPriceHistory> ProductPriceHistories { get; }
    IQueryable<ProductVariant> ProductVariants { get; }
    IQueryable<VariantOption> VariantOptions { get; }
    IQueryable<VariantValue> VariantValues { get; }
    IQueryable<Cart> Carts { get; }
    IQueryable<CartItem> CartItems { get; }
    IQueryable<Coupon> Coupons { get; }
    IQueryable<CouponUsage> CouponUsages { get; }
    IQueryable<Order> Orders { get; }
    IQueryable<OrderItem> OrderItems { get; }
    IQueryable<OrderStatusHistory> OrderStatusHistories { get; }
    IQueryable<Payment> Payments { get; }
    IQueryable<PointTransaction> PointTransactions { get; }
    IQueryable<Review> Reviews { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
