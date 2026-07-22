using FlashSale.Application.Common.Interfaces;
using FlashSale.Application.DTOs.Common;
using FlashSale.Application.DTOs.Orders;
using FlashSale.Domain.Entities;
using FlashSale.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlashSale.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private const int MaxConcurrencyRetries = 3;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OrderResponseDto> CreateOrderAsync(string userId, CreateOrderRequestDto dto, CancellationToken cancellationToken = default)
    {
        // 1. Idempotency Check: Look for pre-existing order with identical (UserId, IdempotencyKey)
        if (!string.IsNullOrWhiteSpace(dto.IdempotencyKey))
        {
            var existingOrder = await _context.Orders
                .AsNoTracking()
                .Include(o => o.FlashSaleItem)
                    .ThenInclude(f => f.Product)
                .FirstOrDefaultAsync(o => o.UserId == userId && o.IdempotencyKey == dto.IdempotencyKey, cancellationToken);

            if (existingOrder != null)
            {
                // Return original purchase receipt without executing duplicate stock deduction
                return MapToDto(existingOrder, existingOrder.FlashSaleItem.Product.Name);
            }
        }

        // 2. Transactional Purchase Execution with Optimistic Concurrency Retries
        for (int attempt = 1; attempt <= MaxConcurrencyRetries; attempt++)
        {
            if (attempt > 1)
            {
                _context.ChangeTracker.Clear();
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var item = await _context.FlashSaleItems
                    .Include(f => f.Product)
                    .FirstOrDefaultAsync(f => f.Id == dto.FlashSaleItemId, cancellationToken);

                if (item == null)
                {
                    throw new KeyNotFoundException($"Flash Sale item with ID '{dto.FlashSaleItemId}' was not found.");
                }

                var nowUtc = DateTime.UtcNow;
                if (!item.IsCurrentlyActive(nowUtc))
                {
                    throw new InvalidOperationException("Flash sale event is not currently active.");
                }

                // Deduct inventory (Domain guard clause enforces AvailableStock >= quantity)
                item.DeductStock(dto.Quantity);

                var order = new Order(
                    userId: userId,
                    flashSaleItemId: dto.FlashSaleItemId,
                    quantity: dto.Quantity,
                    unitPrice: item.SalePrice,
                    idempotencyKey: dto.IdempotencyKey
                );

                _context.Orders.Add(order);

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return MapToDto(order, item.Product.Name);
            }
            catch (DbUpdateException) when (!string.IsNullOrWhiteSpace(dto.IdempotencyKey))
            {
                await transaction.RollbackAsync(cancellationToken);

                // Handle concurrent duplicate requests hitting unique index on IdempotencyKey simultaneously
                var duplicateOrder = await _context.Orders
                    .AsNoTracking()
                    .Include(o => o.FlashSaleItem)
                        .ThenInclude(f => f.Product)
                    .FirstOrDefaultAsync(o => o.UserId == userId && o.IdempotencyKey == dto.IdempotencyKey, cancellationToken);

                if (duplicateOrder != null)
                {
                    return MapToDto(duplicateOrder, duplicateOrder.FlashSaleItem.Product.Name);
                }

                throw;
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync(cancellationToken);

                if (attempt == MaxConcurrencyRetries)
                {
                    throw new InvalidOperationException("High demand concurrency collision occurred while reserving stock. Please try placing your order again.");
                }

                await Task.Delay(50 * attempt, cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        throw new InvalidOperationException("Failed to process order after maximum retries.");
    }

    public async Task<OrderResponseDto?> GetOrderByIdAsync(Guid orderId, string userId, CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.FlashSaleItem)
                .ThenInclude(f => f.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId, cancellationToken);

        return order == null ? null : MapToDto(order, order.FlashSaleItem.Product.Name);
    }

    public async Task<PagedResultDto<OrderResponseDto>> GetUserOrdersAsync(string userId, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50;

        var totalCount = await _context.Orders.CountAsync(o => o.UserId == userId, cancellationToken);

        var orders = await _context.Orders
            .AsNoTracking()
            .Include(o => o.FlashSaleItem)
                .ThenInclude(f => f.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = orders.Select(o => MapToDto(o, o.FlashSaleItem.Product.Name));

        return PagedResultDto<OrderResponseDto>.Create(dtos, pageNumber, pageSize, totalCount);
    }

    private static OrderResponseDto MapToDto(Order order, string productName)
    {
        return new OrderResponseDto(
            Id: order.Id,
            UserId: order.UserId,
            FlashSaleItemId: order.FlashSaleItemId,
            ProductName: productName,
            Quantity: order.Quantity,
            UnitPrice: order.UnitPrice,
            TotalPrice: order.TotalPrice,
            Status: order.Status.ToString(),
            IdempotencyKey: order.IdempotencyKey,
            CreatedAtUtc: order.CreatedAtUtc
        );
    }
}
