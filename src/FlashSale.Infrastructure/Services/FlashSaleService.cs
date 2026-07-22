using FlashSale.Application.Common.Interfaces;
using FlashSale.Application.DTOs.Common;
using FlashSale.Application.DTOs.FlashSale;
using FlashSale.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlashSale.Infrastructure.Services;

public class FlashSaleService : IFlashSaleService
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private const string ActiveFlashSalesCacheKey = "flashsales:active";

    public FlashSaleService(IApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<FlashSaleResponseDto> CreateFlashSaleAsync(CreateFlashSaleRequestDto dto, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == dto.ProductId, cancellationToken);
        if (product == null)
        {
            throw new KeyNotFoundException($"Product with ID '{dto.ProductId}' was not found.");
        }

        if (product.StockQuantity < dto.FlashStock)
        {
            throw new InvalidOperationException($"Insufficient catalog stock to allocate flash sale. Catalog stock: {product.StockQuantity}, Requested flash stock: {dto.FlashStock}.");
        }

        // Deduct allocated stock from regular catalog stock
        product.AdjustStock(-dto.FlashStock);

        var flashSaleItem = new FlashSaleItem(
            productId: dto.ProductId,
            salePrice: dto.SalePrice,
            flashStock: dto.FlashStock,
            startTimeUtc: dto.StartTimeUtc,
            endTimeUtc: dto.EndTimeUtc
        );

        _context.FlashSaleItems.Add(flashSaleItem);
        await _context.SaveChangesAsync(cancellationToken);

        // Invalidate active flash sales cache so next read fetches new sale event
        await _cacheService.RemoveAsync(ActiveFlashSalesCacheKey, cancellationToken);

        return MapToDto(flashSaleItem, product.Name, product.Price);
    }

    public async Task<FlashSaleResponseDto?> GetFlashSaleByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"flashsale:{id}";

        // 1. Check Redis Cache (Cache HIT)
        var cachedItem = await _cacheService.GetAsync<FlashSaleResponseDto>(cacheKey, cancellationToken);
        if (cachedItem != null)
        {
            return cachedItem;
        }

        // 2. Cache MISS -> Query SQL Server Database
        var item = await _context.FlashSaleItems
            .AsNoTracking()
            .Include(f => f.Product)
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

        if (item == null) return null;

        var dto = MapToDto(item, item.Product.Name, item.Product.Price);

        // 3. Populate Redis Cache (TTL: 5 Minutes)
        await _cacheService.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(5), cancellationToken);

        return dto;
    }

    public async Task<IEnumerable<FlashSaleResponseDto>> GetActiveFlashSalesAsync(CancellationToken cancellationToken = default)
    {
        // 1. Cache-Aside Pattern: Check Redis Cache First (Cache HIT)
        var cachedItems = await _cacheService.GetAsync<List<FlashSaleResponseDto>>(ActiveFlashSalesCacheKey, cancellationToken);
        if (cachedItems != null)
        {
            return cachedItems;
        }

        // 2. Cache MISS: Query SQL Server Database
        var nowUtc = DateTime.UtcNow;

        var items = await _context.FlashSaleItems
            .AsNoTracking()
            .Include(f => f.Product)
            .Where(f => f.IsActive && f.StartTimeUtc <= nowUtc && f.EndTimeUtc >= nowUtc && f.AvailableStock > 0)
            .OrderBy(f => f.EndTimeUtc)
            .ToListAsync(cancellationToken);

        var result = items.Select(f => MapToDto(f, f.Product.Name, f.Product.Price)).ToList();

        // 3. Populate Redis Cache (TTL: 3 Minutes)
        await _cacheService.SetAsync(ActiveFlashSalesCacheKey, result, TimeSpan.FromMinutes(3), cancellationToken);

        return result;
    }

    public async Task<PagedResultDto<FlashSaleResponseDto>> GetFlashSalesAsync(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50;

        var totalCount = await _context.FlashSaleItems.CountAsync(cancellationToken);

        var items = await _context.FlashSaleItems
            .AsNoTracking()
            .Include(f => f.Product)
            .OrderByDescending(f => f.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(f => MapToDto(f, f.Product.Name, f.Product.Price));

        return PagedResultDto<FlashSaleResponseDto>.Create(dtos, pageNumber, pageSize, totalCount);
    }

    private static FlashSaleResponseDto MapToDto(FlashSaleItem item, string productName, decimal originalPrice)
    {
        var nowUtc = DateTime.UtcNow;
        return new FlashSaleResponseDto(
            Id: item.Id,
            ProductId: item.ProductId,
            ProductName: productName,
            OriginalPrice: originalPrice,
            SalePrice: item.SalePrice,
            FlashStock: item.FlashStock,
            AvailableStock: item.AvailableStock,
            StartTimeUtc: item.StartTimeUtc,
            EndTimeUtc: item.EndTimeUtc,
            IsActive: item.IsActive,
            IsCurrentlyActive: item.IsCurrentlyActive(nowUtc)
        );
    }
}
