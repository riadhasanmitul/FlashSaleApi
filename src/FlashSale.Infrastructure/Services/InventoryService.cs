using FlashSale.Application.Common.Interfaces;
using FlashSale.Application.DTOs.Inventory;
using Microsoft.EntityFrameworkCore;

namespace FlashSale.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly IApplicationDbContext _context;

    public InventoryService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryStatusDto?> GetInventoryStatusAsync(Guid flashSaleItemId, CancellationToken cancellationToken = default)
    {
        var item = await _context.FlashSaleItems
            .AsNoTracking()
            .Include(f => f.Product)
            .FirstOrDefaultAsync(f => f.Id == flashSaleItemId, cancellationToken);

        if (item == null)
        {
            return null;
        }

        var reservedStock = item.FlashStock - item.AvailableStock;
        var hasStock = item.AvailableStock > 0;

        return new InventoryStatusDto(
            FlashSaleItemId: item.Id,
            ProductId: item.ProductId,
            ProductName: item.Product.Name,
            FlashStock: item.FlashStock,
            AvailableStock: item.AvailableStock,
            ReservedStock: reservedStock,
            HasStock: hasStock
        );
    }

    public async Task<ReserveStockResponseDto> DeductStockAsync(Guid flashSaleItemId, int quantity, CancellationToken cancellationToken = default)
    {
        var item = await _context.FlashSaleItems
            .FirstOrDefaultAsync(f => f.Id == flashSaleItemId, cancellationToken);

        if (item == null)
        {
            throw new KeyNotFoundException($"Flash Sale item with ID '{flashSaleItemId}' was not found.");
        }

        if (!item.IsActive)
        {
            throw new InvalidOperationException("Cannot deduct stock for an inactive flash sale item.");
        }

        // Domain method validates quantity > 0 and AvailableStock >= quantity
        item.DeductStock(quantity);

        await _context.SaveChangesAsync(cancellationToken);

        return new ReserveStockResponseDto(
            FlashSaleItemId: item.Id,
            QuantityDeducted: quantity,
            RemainingStock: item.AvailableStock
        );
    }
}
