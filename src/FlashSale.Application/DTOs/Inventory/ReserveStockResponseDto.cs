namespace FlashSale.Application.DTOs.Inventory;

public record ReserveStockResponseDto(
    Guid FlashSaleItemId,
    int QuantityDeducted,
    int RemainingStock
);
