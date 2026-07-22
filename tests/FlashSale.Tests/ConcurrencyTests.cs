using FlashSale.Domain.Entities;
using Xunit;

namespace FlashSale.Tests;

public class ConcurrencyTests
{
    [Fact]
    public void FlashSaleItem_DeductStock_ShouldReduceAvailableStock_WhenStockIsSufficient()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var item = new FlashSaleItem(
            productId: productId,
            salePrice: 199.99m,
            flashStock: 10,
            startTimeUtc: DateTime.UtcNow.AddHours(-1),
            endTimeUtc: DateTime.UtcNow.AddHours(2)
        );

        // Act
        item.DeductStock(3);

        // Assert
        Assert.Equal(7, item.AvailableStock);
    }

    [Fact]
    public void FlashSaleItem_DeductStock_ShouldThrowInvalidOperationException_WhenStockIsInsufficient()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var item = new FlashSaleItem(
            productId: productId,
            salePrice: 199.99m,
            flashStock: 2,
            startTimeUtc: DateTime.UtcNow.AddHours(-1),
            endTimeUtc: DateTime.UtcNow.AddHours(2)
        );

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => item.DeductStock(5));
        Assert.Contains("Insufficient flash sale stock", exception.Message);
        Assert.Equal(2, item.AvailableStock);
    }
}
