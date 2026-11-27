namespace GreenGrocersApp.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsSoldOut { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    // Computed in code, not stored in the database
    public bool IsAvailable => !IsSoldOut && StockQuantity > 0;

    public bool CanAddToCart(int quantity) =>
        IsAvailable && quantity > 0 && quantity <= StockQuantity;
}
