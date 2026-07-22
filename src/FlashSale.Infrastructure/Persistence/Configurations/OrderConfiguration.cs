using FlashSale.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashSale.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(o => o.Quantity)
            .IsRequired();

        builder.Property(o => o.UnitPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(o => o.TotalPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(o => o.IdempotencyKey)
            .HasMaxLength(100);

        // Unique index for idempotency enforcement
        builder.HasIndex(o => o.IdempotencyKey)
            .IsUnique()
            .HasFilter("[IdempotencyKey] IS NOT NULL");

        // Relationship: FlashSaleItem (1) -> Orders (N)
        builder.HasOne(o => o.FlashSaleItem)
            .WithMany(f => f.Orders)
            .HasForeignKey(o => o.FlashSaleItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
