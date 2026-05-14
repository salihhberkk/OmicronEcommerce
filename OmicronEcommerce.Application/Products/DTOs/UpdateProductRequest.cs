namespace OmicronECommerce.Application.Products.DTOs;

public class UpdateProductRequest
{
    public string Title { get; set; }
    public string Description { get; set; }
    public Guid CategoryId { get; set; }
    public int StockQuantity { get; set; }
    public string RowVersion { get; set; }
}