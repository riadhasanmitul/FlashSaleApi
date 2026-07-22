namespace FlashSale.Application.DTOs.Products;

public record ProductResponseDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc
);
