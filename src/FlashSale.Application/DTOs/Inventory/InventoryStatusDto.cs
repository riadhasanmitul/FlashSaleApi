namespace FlashSale.Application.DTOs.Inventory;

public record InventoryStatusDto(
    Guid FlashSaleItemId,
    Guid ProductId,
    string ProductName,
    int FlashStock,
    int AvailableStock,
    int ReservedStock,
    bool HasStock
);
