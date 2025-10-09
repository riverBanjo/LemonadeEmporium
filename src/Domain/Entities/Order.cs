namespace LemonadeEmporium.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public string CustomerId { get; private set; }
    public decimal Total { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsLocked { get; private set; }
    public bool IsDeleted { get; private set; }
    
    private readonly List<OrderItem> _items = new();
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    // Private constructor for EF Core
    private Order() 
    {
        CustomerId = string.Empty;
    }

    public Order(string customerId, IEnumerable<OrderItem> items)
    {
        if (string.IsNullOrWhiteSpace(customerId))
            throw new ArgumentException("CustomerId cannot be null or empty", nameof(customerId));

        var itemsList = items?.ToList() ?? throw new ArgumentNullException(nameof(items));
        if (!itemsList.Any())
            throw new ArgumentException("Order must have at least one item", nameof(items));

        Id = Guid.NewGuid();
        CustomerId = customerId;
        CreatedAt = DateTime.UtcNow;
        IsLocked = false;
        IsDeleted = false;

        foreach (var item in itemsList)
        {
            _items.Add(item);
        }

        RecalculateTotal();
    }

    public void UpdateItems(IEnumerable<OrderItem> items)
    {
        if (IsLocked)
            throw new InvalidOperationException("Cannot update a locked order");

        var itemsList = items?.ToList() ?? throw new ArgumentNullException(nameof(items));
        if (!itemsList.Any())
            throw new ArgumentException("Order must have at least one item", nameof(items));

        _items.Clear();
        foreach (var item in itemsList)
        {
            _items.Add(item);
        }

        RecalculateTotal();
    }

    public void Lock()
    {
        IsLocked = true;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
    }

    private void RecalculateTotal()
    {
        Total = _items.Sum(item => item.Quantity * item.Price);
    }
}
