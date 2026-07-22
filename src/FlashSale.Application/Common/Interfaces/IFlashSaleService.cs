using FlashSale.Application.DTOs.Common;
using FlashSale.Application.DTOs.FlashSale;

namespace FlashSale.Application.Common.Interfaces;

public interface IFlashSaleService
{
    Task<FlashSaleResponseDto> CreateFlashSaleAsync(CreateFlashSaleRequestDto dto, CancellationToken cancellationToken = default);
    Task<FlashSaleResponseDto?> GetFlashSaleByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<FlashSaleResponseDto>> GetActiveFlashSalesAsync(CancellationToken cancellationToken = default);
    Task<PagedResultDto<FlashSaleResponseDto>> GetFlashSalesAsync(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default);
}
