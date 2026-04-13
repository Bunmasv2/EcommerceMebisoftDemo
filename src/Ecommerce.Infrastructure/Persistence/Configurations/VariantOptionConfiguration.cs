using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class VariantOptionConfiguration : IEntityTypeConfiguration<VariantOption>
{
    public void Configure(EntityTypeBuilder<VariantOption> builder)
    {
        builder.ToTable("VariantOptions");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasDefaultValueSql("newid()");

        builder.Property(o => o.Name).HasMaxLength(100).IsRequired();

        builder.Property(o => o.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(o => o.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
