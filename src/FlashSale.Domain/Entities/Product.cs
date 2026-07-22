using FlashSale.Domain.Common;

namespace FlashSale.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }

    // Navigation property
    public ICollection<FlashSaleItem> FlashSaleItems { get; private set; } = new List<FlashSaleItem>();

    private Product() { } // Required for EF Core reflection

    public Product(string name, string description, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty.", nameof(name));
        
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        if (stockQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(stockQuantity), "Stock quantity cannot be negative.");

        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
    }

    public void UpdateDetails(string name, string description, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty.", nameof(name));
        
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        Name = name;
        Description = description;
        Price = price;
        UpdateTimestamp();
    }

    public void AdjustStock(int delta)
    {
        if (StockQuantity + delta < 0)
            throw new InvalidOperationException("Insufficient inventory to adjust stock.");

        StockQuantity += delta;
        UpdateTimestamp();
    }
}
