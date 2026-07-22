namespace FlashSale.Application.DTOs.Products;

public record UpdateProductRequestDto(
    string Name,
    string Description,
    decimal Price
);
