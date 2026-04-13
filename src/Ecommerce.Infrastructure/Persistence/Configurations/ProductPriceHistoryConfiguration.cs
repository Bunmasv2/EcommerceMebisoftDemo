using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class ProductPriceHistoryConfiguration : IEntityTypeConfiguration<ProductPriceHistory>
{
    public void Configure(EntityTypeBuilder<ProductPriceHistory> builder)
    {
        builder.ToTable("ProductPriceHistories");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).HasDefaultValueSql("newid()");

        builder.Property(h => h.OldPrice).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(h => h.NewPrice).HasColumnType("decimal(18,2)").IsRequired();

        builder.HasOne(h => h.Product)
            .WithMany(p => p.PriceHistories)
            .HasForeignKey(h => h.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(h => h.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(h => h.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
