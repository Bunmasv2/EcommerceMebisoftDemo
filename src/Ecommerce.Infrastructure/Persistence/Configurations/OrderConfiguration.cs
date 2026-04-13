using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasDefaultValueSql("newid()");

        builder.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(o => o.DiscountAmount).HasColumnType("decimal(18,2)");
        builder.Property(o => o.FinalAmount).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(o => o.Status)
            .HasColumnType("varchar(50)")
            .HasDefaultValue("Pending")
            .IsRequired();

        // CHECK CONSTRAINT: Status in allowed values
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Order_Status",
            "[Status] = 'Cancelled' OR [Status] = 'Shipped' OR [Status] = 'Paid' OR [Status] = 'Pending'"
        ));

        builder.HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict); // Không xóa cascade để tránh mất lịch sử

        builder.Property(o => o.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(o => o.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
