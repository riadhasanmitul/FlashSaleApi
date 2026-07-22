using FlashSale.Application.DTOs.Inventory;

namespace FlashSale.Application.Common.Interfaces;

public interface IInventoryService
{
    Task<InventoryStatusDto?> GetInventoryStatusAsync(Guid flashSaleItemId, CancellationToken cancellationToken = default);
    Task<ReserveStockResponseDto> DeductStockAsync(Guid flashSaleItemId, int quantity, CancellationToken cancellationToken = default);
}
