namespace OmicronECommerce.Application.Categories.DTOs;

public class UpdateCategoryRequest
{
    public string Name { get; set; }
    public int MinimumStockQuantity { get; set; }
}