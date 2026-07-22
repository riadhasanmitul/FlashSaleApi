using FlashSale.Domain.Entities;
using FlashSale.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace FlashSale.Tests.Domain;

public class OrderEntityTests
{
    [Fact]
    public void Order_Creation_ShouldCalculateTotalPriceCorrectly()
    {
        // Arrange & Act
        var order = new Order(
            userId: "user_123",
            flashSaleItemId: Guid.NewGuid(),
            quantity: 3,
            unitPrice: 150.00m,
            idempotencyKey: "key_abc"
        );

        // Assert
        order.Quantity.Should().Be(3);
        order.UnitPrice.Should().Be(150.00m);
        order.TotalPrice.Should().Be(450.00m);
        order.Status.Should().Be(OrderStatus.Completed);
        order.IdempotencyKey.Should().Be("key_abc");
    }

    [Fact]
    public void Order_Creation_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsZeroOrNegative()
    {
        // Act
        Action act = () => new Order("user_123", Guid.NewGuid(), 0, 100.00m);

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage("*Order quantity must be positive*");
    }
}
