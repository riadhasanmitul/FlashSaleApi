using FlashSale.Domain.Entities;
using Xunit;

namespace FlashSale.Tests;

public class IdempotencyTests
{
    [Fact]
    public void Order_Creation_ShouldAssignIdempotencyKey_WhenKeyIsProvided()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var flashSaleItemId = Guid.NewGuid();
        var idempotencyKey = "req_test_12345";

        // Act
        var order = new Order(
            userId: userId,
            flashSaleItemId: flashSaleItemId,
            quantity: 1,
            unitPrice: 99.99m,
            idempotencyKey: idempotencyKey
        );

        // Assert
        Assert.Equal(idempotencyKey, order.IdempotencyKey);
        Assert.Equal(userId, order.UserId);
        Assert.Equal(99.99m, order.TotalPrice);
    }

    [Fact]
    public void Order_Creation_ShouldAllowNullIdempotencyKey()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var flashSaleItemId = Guid.NewGuid();

        // Act
        var order = new Order(
            userId: userId,
            flashSaleItemId: flashSaleItemId,
            quantity: 2,
            unitPrice: 50.00m,
            idempotencyKey: null
        );

        // Assert
        Assert.Null(order.IdempotencyKey);
        Assert.Equal(100.00m, order.TotalPrice);
    }
}
