using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("OrderStatusHistories");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).HasDefaultValueSql("newid()");

        builder.Property(h => h.OldStatus).HasColumnType("varchar(50)").IsRequired();
        builder.Property(h => h.NewStatus).HasColumnType("varchar(50)").IsRequired();
        builder.Property(h => h.ChangedByUserId).HasColumnType("varchar(50)");

        builder.HasOne(h => h.Order)
            .WithMany(o => o.StatusHistories)
            .HasForeignKey(h => h.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(h => h.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(h => h.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
