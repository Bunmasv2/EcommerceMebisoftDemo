using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class PointTransactionConfiguration : IEntityTypeConfiguration<PointTransaction>
{
    public void Configure(EntityTypeBuilder<PointTransaction> builder)
    {
        builder.ToTable("PointTransactions");

        builder.HasKey(pt => pt.Id);
        builder.Property(pt => pt.Id).HasDefaultValueSql("newid()");

        builder.Property(pt => pt.TransactionType).HasColumnType("varchar(20)").IsRequired();
        builder.Property(pt => pt.Reason).HasMaxLength(255).IsRequired();

        builder.HasOne(pt => pt.User)
            .WithMany(u => u.PointTransactions)
            .HasForeignKey(pt => pt.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(pt => pt.CreatedBy).HasMaxLength(int.MaxValue);
        builder.Property(pt => pt.LastModifiedBy).HasMaxLength(int.MaxValue);
    }
}
