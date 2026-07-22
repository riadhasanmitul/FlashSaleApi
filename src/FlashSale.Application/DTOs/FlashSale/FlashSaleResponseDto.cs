namespace FlashSale.Application.DTOs.FlashSale;

public record FlashSaleResponseDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    decimal OriginalPrice,
    decimal SalePrice,
    int FlashStock,
    int AvailableStock,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc,
    bool IsActive,
    bool IsCurrentlyActive
);
