using FlashSale.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace FlashSale.Tests.Domain;

public class FlashSaleItemEntityTests
{
    [Fact]
    public void IsCurrentlyActive_ShouldReturnTrue_WhenTimeIsWithinWindowAndStockIsAvailable()
    {
        // Arrange
        var nowUtc = DateTime.UtcNow;
        var item = new FlashSaleItem(
            productId: Guid.NewGuid(),
            salePrice: 49.99m,
            flashStock: 20,
            startTimeUtc: nowUtc.AddMinutes(-30),
            endTimeUtc: nowUtc.AddMinutes(30)
        );

        // Act
        var isActive = item.IsCurrentlyActive(nowUtc);

        // Assert
        isActive.Should().BeTrue();
    }

    [Fact]
    public void IsCurrentlyActive_ShouldReturnFalse_WhenSaleHasEnded()
    {
        // Arrange
        var nowUtc = DateTime.UtcNow;
        var item = new FlashSaleItem(
            productId: Guid.NewGuid(),
            salePrice: 49.99m,
            flashStock: 20,
            startTimeUtc: nowUtc.AddHours(-2),
            endTimeUtc: nowUtc.AddHours(-1)
        );

        // Act
        var isActive = item.IsCurrentlyActive(nowUtc);

        // Assert
        isActive.Should().BeFalse();
    }

    [Fact]
    public void DeductStock_ShouldReduceAvailableStock_WhenQuantityIsValid()
    {
        // Arrange
        var item = new FlashSaleItem(
            productId: Guid.NewGuid(),
            salePrice: 99.00m,
            flashStock: 10,
            startTimeUtc: DateTime.UtcNow.AddMinutes(-10),
            endTimeUtc: DateTime.UtcNow.AddMinutes(50)
        );

        // Act
        item.DeductStock(4);

        // Assert
        item.AvailableStock.Should().Be(6);
    }
}
