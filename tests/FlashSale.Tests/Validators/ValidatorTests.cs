using FlashSale.Application.DTOs.FlashSale;
using FlashSale.Application.DTOs.Orders;
using FlashSale.Application.DTOs.Products;
using FlashSale.Application.Validators;
using FluentAssertions;
using Xunit;

namespace FlashSale.Tests.Validators;

public class ValidatorTests
{
    [Fact]
    public void CreateOrderRequestDtoValidator_ShouldHaveError_WhenQuantityIsZero()
    {
        // Arrange
        var validator = new CreateOrderRequestDtoValidator();
        var dto = new CreateOrderRequestDto(FlashSaleItemId: Guid.NewGuid(), Quantity: 0);

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Quantity");
    }

    [Fact]
    public void CreateProductRequestDtoValidator_ShouldHaveError_WhenPriceIsZeroOrNegative()
    {
        // Arrange
        var validator = new CreateProductRequestDtoValidator();
        var dto = new CreateProductRequestDto(Name: "Test Product", Description: "Desc", Price: -10.00m, StockQuantity: 5);

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Price");
    }

    [Fact]
    public void CreateFlashSaleRequestDtoValidator_ShouldHaveError_WhenEndTimeIsBeforeStartTime()
    {
        // Arrange
        var validator = new CreateFlashSaleRequestDtoValidator();
        var nowUtc = DateTime.UtcNow;
        var dto = new CreateFlashSaleRequestDto(
            ProductId: Guid.NewGuid(),
            SalePrice: 99.99m,
            FlashStock: 10,
            StartTimeUtc: nowUtc,
            EndTimeUtc: nowUtc.AddHours(-1)
        );

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "EndTimeUtc");
    }
}
