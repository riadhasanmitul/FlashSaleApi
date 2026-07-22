namespace FlashSale.Application.DTOs.Orders;

public record OrderResponseDto(
    Guid Id,
    string UserId,
    Guid FlashSaleItemId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice,
    string Status,
    string? IdempotencyKey,
    DateTime CreatedAtUtc
);
