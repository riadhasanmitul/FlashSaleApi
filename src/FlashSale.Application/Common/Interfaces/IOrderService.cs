using FlashSale.Application.DTOs.Common;
using FlashSale.Application.DTOs.Orders;

namespace FlashSale.Application.Common.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> CreateOrderAsync(string userId, CreateOrderRequestDto dto, CancellationToken cancellationToken = default);
    Task<OrderResponseDto?> GetOrderByIdAsync(Guid orderId, string userId, CancellationToken cancellationToken = default);
    Task<PagedResultDto<OrderResponseDto>> GetUserOrdersAsync(string userId, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default);
}
