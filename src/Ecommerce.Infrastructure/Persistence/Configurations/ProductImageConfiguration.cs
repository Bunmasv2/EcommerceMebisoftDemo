using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("ProductImages");

        builder.HasKey(pi => pi.Id);
        builder.Property(pi => pi.Id).HasDefaultValueSql("newid()");

        builder.Property(pi => pi.Url).HasMaxLength(1000).IsRequired();
        builder.Property(pi => pi.IsMain).HasDefaultValue(false);

        builder.HasOne(pi => pi.Product)
            .WithMany(p => p.Images)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(pi => pi.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(pi => pi.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
