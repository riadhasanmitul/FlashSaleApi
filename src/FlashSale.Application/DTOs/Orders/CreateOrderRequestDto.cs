namespace FlashSale.Application.DTOs.Orders;

public record CreateOrderRequestDto(
    Guid FlashSaleItemId,
    int Quantity,
    string? IdempotencyKey = null
);
