using FlashSale.Domain.Common;

namespace FlashSale.Domain.Entities;

public class FlashSaleItem : BaseEntity
{
    public Guid ProductId { get; private set; }
    public decimal SalePrice { get; private set; }
    public int FlashStock { get; private set; }
    public int AvailableStock { get; private set; }
    public DateTime StartTimeUtc { get; private set; }
    public DateTime EndTimeUtc { get; private set; }
    public bool IsActive { get; private set; }

    // Concurrency Token (Optimistic Locking via RowVersion/Timestamp)
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    // Navigation Properties
    public Product Product { get; private set; } = null!;
    public ICollection<Order> Orders { get; private set; } = new List<Order>();

    private FlashSaleItem() { } // Required for EF Core reflection

    public FlashSaleItem(Guid productId, decimal salePrice, int flashStock, DateTime startTimeUtc, DateTime endTimeUtc)
    {
        if (salePrice < 0)
            throw new ArgumentOutOfRangeException(nameof(salePrice), "Sale price cannot be negative.");

        if (flashStock <= 0)
            throw new ArgumentOutOfRangeException(nameof(flashStock), "Flash stock must be greater than zero.");

        if (endTimeUtc <= startTimeUtc)
            throw new ArgumentException("End time must be strictly after start time.", nameof(endTimeUtc));

        ProductId = productId;
        SalePrice = salePrice;
        FlashStock = flashStock;
        AvailableStock = flashStock;
        StartTimeUtc = startTimeUtc;
        EndTimeUtc = endTimeUtc;
        IsActive = true;
    }

    public bool IsCurrentlyActive(DateTime nowUtc)
    {
        return IsActive && nowUtc >= StartTimeUtc && nowUtc <= EndTimeUtc;
    }

    public void DeductStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity to deduct must be greater than zero.");

        if (AvailableStock < quantity)
            throw new InvalidOperationException($"Insufficient flash sale stock. Requested: {quantity}, Available: {AvailableStock}.");

        AvailableStock -= quantity;
        UpdateTimestamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }
}
