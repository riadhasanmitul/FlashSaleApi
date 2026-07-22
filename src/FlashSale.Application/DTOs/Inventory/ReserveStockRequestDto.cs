namespace FlashSale.Application.DTOs.Inventory;

public record ReserveStockRequestDto(
    Guid FlashSaleItemId,
    int Quantity
);
