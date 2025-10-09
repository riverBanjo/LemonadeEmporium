namespace LemonadeEmporium.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public string Sku { get; private set; }
    public int Quantity { get; private set; }
    public decimal Price { get; private set; }

    // Navigation property
    public Order Order { get; private set; } = null!;

    // Private constructor for EF Core
    private OrderItem() 
    {
        Sku = string.Empty;
    }

    public OrderItem(string sku, int quantity, decimal price)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU cannot be null or empty", nameof(sku));
        
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));
        
        if (price < 0)
            throw new ArgumentException("Price cannot be negative", nameof(price));

        Id = Guid.NewGuid();
        Sku = sku;
        Quantity = quantity;
        Price = price;
    }
}
