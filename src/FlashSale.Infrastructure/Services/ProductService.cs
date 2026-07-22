using FlashSale.Application.Common.Interfaces;
using FlashSale.Application.DTOs.Common;
using FlashSale.Application.DTOs.Products;
using FlashSale.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlashSale.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly IApplicationDbContext _context;

    public ProductService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProductResponseDto> CreateProductAsync(CreateProductRequestDto dto, CancellationToken cancellationToken = default)
    {
        var product = new Product(dto.Name, dto.Description, dto.Price, dto.StockQuantity);

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(product);
    }

    public async Task<ProductResponseDto> UpdateProductAsync(Guid id, UpdateProductRequestDto dto, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product == null)
        {
            throw new KeyNotFoundException($"Product with ID '{id}' was not found.");
        }

        product.UpdateDetails(dto.Name, dto.Description, dto.Price);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(product);
    }

    public async Task DeleteProductAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product == null)
        {
            throw new KeyNotFoundException($"Product with ID '{id}' was not found.");
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<ProductResponseDto?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return product == null ? null : MapToDto(product);
    }

    public async Task<PagedResultDto<ProductResponseDto>> GetProductsAsync(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50; // Guard clause against memory exhaustion

        var totalCount = await _context.Products.CountAsync(cancellationToken);

        var products = await _context.Products
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => MapToDto(p))
            .ToListAsync(cancellationToken);

        return PagedResultDto<ProductResponseDto>.Create(products, pageNumber, pageSize, totalCount);
    }

    private static ProductResponseDto MapToDto(Product product)
    {
        return new ProductResponseDto(
            Id: product.Id,
            Name: product.Name,
            Description: product.Description,
            Price: product.Price,
            StockQuantity: product.StockQuantity,
            CreatedAtUtc: product.CreatedAtUtc,
            UpdatedAtUtc: product.UpdatedAtUtc
        );
    }
}
