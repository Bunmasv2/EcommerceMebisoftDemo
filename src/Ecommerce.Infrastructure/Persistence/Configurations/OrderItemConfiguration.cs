using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasKey(oi => oi.Id);
        builder.Property(oi => oi.Id).HasDefaultValueSql("newid()");

        builder.Property(oi => oi.Price).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(oi => oi.ProductName).HasMaxLength(255).IsRequired();

        builder.HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Cascade từ Product → OrderItem. Nếu không muốn xóa product xóa order, đổi thành Restrict.
        builder.HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(oi => oi.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(oi => oi.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
