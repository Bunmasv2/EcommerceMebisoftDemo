using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasDefaultValueSql("newid()");

        builder.Property(r => r.Rating).IsRequired();
        builder.Property(r => r.Comment).IsRequired();

        // Review → Order: Cascade (xóa order → xóa review)
        builder.HasOne(r => r.Order)
            .WithMany(o => o.Reviews)
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Review → User: NoAction để tránh multiple cascade path
        builder.HasOne(r => r.User)
            .WithMany(u => u.Reviews)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        // Review → Product: NoAction để tránh multiple cascade path
        builder.HasOne(r => r.Product)
            .WithMany(p => p.Reviews)
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Property(r => r.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(r => r.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
