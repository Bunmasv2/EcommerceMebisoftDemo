using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class CouponUsageConfiguration : IEntityTypeConfiguration<CouponUsage>
{
    public void Configure(EntityTypeBuilder<CouponUsage> builder)
    {
        builder.ToTable("CouponUsages");

        builder.HasKey(cu => cu.Id);
        builder.Property(cu => cu.Id).HasDefaultValueSql("newid()");

        builder.HasOne(cu => cu.Coupon)
            .WithMany(c => c.CouponUsages)
            .HasForeignKey(cu => cu.CouponId)
            .OnDelete(DeleteBehavior.Cascade);

        // No cascade vì Order → CouponUsage có thể gây multiple cascade path
        builder.HasOne(cu => cu.Order)
            .WithMany(o => o.CouponUsages)
            .HasForeignKey(cu => cu.OrderId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(cu => cu.User)
            .WithMany(u => u.CouponUsages)
            .HasForeignKey(cu => cu.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(cu => cu.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(cu => cu.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
