namespace FlashSale.Application.DTOs.FlashSale;

public record CreateFlashSaleRequestDto(
    Guid ProductId,
    decimal SalePrice,
    int FlashStock,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc
);
