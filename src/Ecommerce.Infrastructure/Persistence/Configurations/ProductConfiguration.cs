using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasDefaultValueSql("newid()");

        builder.Property(p => p.Name).HasMaxLength(255).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(1000).IsRequired();
        builder.Property(p => p.Price).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(p => p.Stock).HasDefaultValue(0);
        builder.Property(p => p.IsDeleted).IsRequired();

        // Rowversion / timestamp cho Optimistic Concurrency
        builder.Property(p => p.Version)
            .IsRowVersion()
            .IsRequired();

        // FK → Category (Restrict: không cascade để tránh xóa nhầm category)
        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft-delete filter (chỉ lấy sản phẩm chưa bị xóa mặc định)
        builder.HasQueryFilter(p => !p.IsDeleted);

        builder.Property(p => p.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(p => p.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
