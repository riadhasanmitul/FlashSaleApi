using FlashSale.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashSale.Infrastructure.Persistence.Configurations;

public class FlashSaleItemConfiguration : IEntityTypeConfiguration<FlashSaleItem>
{
    public void Configure(EntityTypeBuilder<FlashSaleItem> builder)
    {
        builder.ToTable("FlashSaleItems");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.SalePrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.FlashStock)
            .IsRequired();

        builder.Property(f => f.AvailableStock)
            .IsRequired();

        builder.Property(f => f.StartTimeUtc)
            .IsRequired();

        builder.Property(f => f.EndTimeUtc)
            .IsRequired();

        builder.Property(f => f.IsActive)
            .IsRequired();

        // Configure RowVersion as SQL Server rowversion/timestamp concurrency token
        builder.Property(f => f.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        // Relationship: Product (1) -> FlashSaleItems (N)
        builder.HasOne(f => f.Product)
            .WithMany(p => p.FlashSaleItems)
            .HasForeignKey(f => f.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
