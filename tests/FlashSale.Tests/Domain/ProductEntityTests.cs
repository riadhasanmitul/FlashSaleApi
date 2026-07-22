using FlashSale.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace FlashSale.Tests.Domain;

public class ProductEntityTests
{
    [Fact]
    public void Product_Creation_ShouldSetPropertiesCorrectly()
    {
        // Arrange & Act
        var product = new Product("Gaming Laptop", "High-performance laptop", 1499.99m, 50);

        // Assert
        product.Name.Should().Be("Gaming Laptop");
        product.Description.Should().Be("High-performance laptop");
        product.Price.Should().Be(1499.99m);
        product.StockQuantity.Should().Be(50);
    }

    [Fact]
    public void AdjustStock_ShouldIncreaseStock_WhenAmountIsPositive()
    {
        // Arrange
        var product = new Product("Smartphone", "Flagship phone", 999.00m, 10);

        // Act
        product.AdjustStock(5);

        // Assert
        product.StockQuantity.Should().Be(15);
    }

    [Fact]
    public void AdjustStock_ShouldThrowInvalidOperationException_WhenStockBecomesNegative()
    {
        // Arrange
        var product = new Product("Tablet", "Pro tablet", 499.00m, 3);

        // Act
        Action act = () => product.AdjustStock(-5);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Insufficient inventory*");
    }
}
