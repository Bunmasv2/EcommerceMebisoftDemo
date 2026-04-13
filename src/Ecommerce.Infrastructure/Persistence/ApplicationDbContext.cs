using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Common;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext, IUnitOfWork
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductPriceHistory> ProductPriceHistories => Set<ProductPriceHistory>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<VariantOption> VariantOptions => Set<VariantOption>();
    public DbSet<VariantValue> VariantValues => Set<VariantValue>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<CouponUsage> CouponUsages => Set<CouponUsage>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PointTransaction> PointTransactions => Set<PointTransaction>();
    public DbSet<Review> Reviews => Set<Review>();

    IQueryable<User> IApplicationDbContext.Users => Users.AsQueryable();
    IQueryable<Category> IApplicationDbContext.Categories => Categories.AsQueryable();
    IQueryable<Product> IApplicationDbContext.Products => Products.AsQueryable();
    IQueryable<ProductImage> IApplicationDbContext.ProductImages => ProductImages.AsQueryable();
    IQueryable<ProductPriceHistory> IApplicationDbContext.ProductPriceHistories => ProductPriceHistories.AsQueryable();
    IQueryable<ProductVariant> IApplicationDbContext.ProductVariants => ProductVariants.AsQueryable();
    IQueryable<VariantOption> IApplicationDbContext.VariantOptions => VariantOptions.AsQueryable();
    IQueryable<VariantValue> IApplicationDbContext.VariantValues => VariantValues.AsQueryable();
    IQueryable<Cart> IApplicationDbContext.Carts => Carts.AsQueryable();
    IQueryable<CartItem> IApplicationDbContext.CartItems => CartItems.AsQueryable();
    IQueryable<Coupon> IApplicationDbContext.Coupons => Coupons.AsQueryable();
    IQueryable<CouponUsage> IApplicationDbContext.CouponUsages => CouponUsages.AsQueryable();
    IQueryable<Order> IApplicationDbContext.Orders => Orders.AsQueryable();
    IQueryable<OrderItem> IApplicationDbContext.OrderItems => OrderItems.AsQueryable();
    IQueryable<OrderStatusHistory> IApplicationDbContext.OrderStatusHistories => OrderStatusHistories.AsQueryable();
    IQueryable<Payment> IApplicationDbContext.Payments => Payments.AsQueryable();
    IQueryable<PointTransaction> IApplicationDbContext.PointTransactions => PointTransactions.AsQueryable();
    IQueryable<Review> IApplicationDbContext.Reviews => Reviews.AsQueryable();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTimeOffset.UtcNow;
                    entry.Entity.LastModifiedAt = DateTimeOffset.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.LastModifiedAt = DateTimeOffset.UtcNow;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
