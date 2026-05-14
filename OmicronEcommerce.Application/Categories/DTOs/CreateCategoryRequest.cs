namespace OmicronECommerce.Application.Categories.DTOs;

public class CreateCategoryRequest
{
    public string Name { get; set; }
    public int MinimumStockQuantity { get; set; }
}