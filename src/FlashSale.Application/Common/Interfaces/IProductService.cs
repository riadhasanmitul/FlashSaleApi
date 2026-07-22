using FlashSale.Application.DTOs.Common;
using FlashSale.Application.DTOs.Products;

namespace FlashSale.Application.Common.Interfaces;

public interface IProductService
{
    Task<ProductResponseDto> CreateProductAsync(CreateProductRequestDto dto, CancellationToken cancellationToken = default);
    Task<ProductResponseDto> UpdateProductAsync(Guid id, UpdateProductRequestDto dto, CancellationToken cancellationToken = default);
    Task DeleteProductAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProductResponseDto?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<ProductResponseDto>> GetProductsAsync(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default);
}
