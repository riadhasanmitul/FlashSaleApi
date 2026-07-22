namespace FlashSale.Application.DTOs.Products;

public record CreateProductRequestDto(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity
);
