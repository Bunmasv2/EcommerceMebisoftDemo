using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasDefaultValueSql("newid()");

        builder.Property(p => p.TransactionId).HasColumnType("varchar(100)").IsRequired();
        builder.Property(p => p.Amount).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(p => p.Status).HasColumnType("varchar(50)").IsRequired();
        builder.Property(p => p.Method).HasColumnType("varchar(50)").IsRequired();

        builder.HasOne(p => p.Order)
            .WithMany(o => o.Payments)
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(p => p.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(p => p.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
