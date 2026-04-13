using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants");

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).HasDefaultValueSql("newid()");

        builder.Property(v => v.Sku).HasMaxLength(100).IsRequired();
        builder.Property(v => v.Price).HasColumnType("decimal(18,2)");
        builder.Property(v => v.Stock).IsRequired();

        builder.HasOne(v => v.Product)
            .WithMany(p => p.Variants)
            .HasForeignKey(v => v.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-many với VariantValue qua bảng ProductVariantValues
        builder.HasMany(v => v.VariantValues)
            .WithMany(vv => vv.ProductVariants)
            .UsingEntity(
                "ProductVariantValues",
                l => l.HasOne(typeof(VariantValue)).WithMany().HasForeignKey("VariantValuesId").OnDelete(DeleteBehavior.Cascade),
                r => r.HasOne(typeof(ProductVariant)).WithMany().HasForeignKey("ProductVariantsId").OnDelete(DeleteBehavior.Cascade)
            );

        builder.Property(v => v.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(v => v.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
