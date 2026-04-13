using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("Coupons");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasDefaultValueSql("newid()");

        builder.Property(c => c.Code).HasColumnType("varchar(50)").IsRequired();
        builder.Property(c => c.DiscountType).HasColumnType("varchar(20)").IsRequired();
        builder.Property(c => c.Value).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(c => c.MinOrderValue).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(c => c.StartDate).HasColumnType("datetime2(7)").IsRequired();
        builder.Property(c => c.EndDate).HasColumnType("datetime2(7)").IsRequired();

        // Rowversion Optimistic Concurrency
        builder.Property(c => c.Version).IsRowVersion();

        // Unique index trên Code
        builder.HasIndex(c => c.Code).IsUnique();

        builder.Property(c => c.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(c => c.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
