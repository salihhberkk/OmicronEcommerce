namespace OmicronECommerce.Domain.Entities;

using Domain.Exceptions;
public class Product
{
    public Guid Id { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public Guid CategoryId { get; private set; }

    public int StockQuantity { get; private set; }

    public bool IsLive { get; private set; }

    public byte[] RowVersion { get; private set; }

    public Category Category { get; private set; }

    private Product()
    {
    }

    public Product(
        string title,
        string description,
        Guid categoryId,
        int stockQuantity)
    {
        Id = Guid.NewGuid();

        SetTitle(title);

        Description = description;
        CategoryId = categoryId;
        StockQuantity = stockQuantity;

        IsLive = false;
    }

    public void Update(
        string title,
        string description,
        Guid categoryId,
        int stockQuantity)
    {
        SetTitle(title);

        Description = description;
        CategoryId = categoryId;
        StockQuantity = stockQuantity;
    }

    public void MakeLive(Category category)
    {
        if (category == null)
            throw new DomainException("Category not found.");

        if (StockQuantity < category.MinimumStockQuantity)
            throw new DomainException("Stock quantity is not enough.");

        IsLive = true;
    }

    public void MakePassive()
    {
        IsLive = false;
    }

    private void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title cannot be empty.");

        if (title.Length > 200)
            throw new DomainException("Title max length is 200.");

        Title = title;
    }
}