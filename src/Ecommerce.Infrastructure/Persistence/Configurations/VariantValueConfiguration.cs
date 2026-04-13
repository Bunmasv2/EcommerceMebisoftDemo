using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class VariantValueConfiguration : IEntityTypeConfiguration<VariantValue>
{
    public void Configure(EntityTypeBuilder<VariantValue> builder)
    {
        builder.ToTable("VariantValues");

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).HasDefaultValueSql("newid()");

        builder.Property(v => v.Value).HasMaxLength(100).IsRequired();

        builder.HasOne(v => v.VariantOption)
            .WithMany(o => o.VariantValues)
            .HasForeignKey(v => v.VariantOptionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(v => v.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(v => v.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
