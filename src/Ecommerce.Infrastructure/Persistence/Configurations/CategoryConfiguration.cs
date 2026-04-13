using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasDefaultValueSql("newid()");

        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();

        builder.Property(c => c.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(c => c.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
