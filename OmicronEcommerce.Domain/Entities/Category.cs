namespace OmicronECommerce.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public int MinimumStockQuantity { get; private set; }

    private readonly List<Product> _products = new();

    public IReadOnlyCollection<Product> Products => _products;

    private Category()
    {
    }

    public Category(
        string name,
        int minimumStockQuantity)
    {
        Id = Guid.NewGuid();

        Name = name;
        MinimumStockQuantity = minimumStockQuantity;
    }
    public void Update(string name, int minimumStockQuantity)
    {
        Name = name;
        MinimumStockQuantity = minimumStockQuantity;
    }
}