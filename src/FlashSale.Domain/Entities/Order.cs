using FlashSale.Domain.Common;
using FlashSale.Domain.Enums;

namespace FlashSale.Domain.Entities;

public class Order : BaseEntity
{
    public string UserId { get; private set; } = string.Empty;
    public Guid FlashSaleItemId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice { get; private set; }
    public OrderStatus Status { get; private set; }
    public string? IdempotencyKey { get; private set; }

    // Navigation Property
    public FlashSaleItem FlashSaleItem { get; private set; } = null!;

    private Order() { } // Required for EF Core reflection

    public Order(string userId, Guid flashSaleItemId, int quantity, decimal unitPrice, string? idempotencyKey = null)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Order quantity must be positive.");

        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");

        UserId = userId;
        FlashSaleItemId = flashSaleItemId;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TotalPrice = quantity * unitPrice;
        Status = OrderStatus.Completed;
        IdempotencyKey = idempotencyKey;
    }

    public void CancelOrder()
    {
        if (Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Order is already cancelled.");

        Status = OrderStatus.Cancelled;
        UpdateTimestamp();
    }
}
