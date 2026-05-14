namespace OmicronECommerce.Application.Products.DTOs;

public class ProductFilterRequest
{
    public string? Search { get; set; }
    public int? MinStock { get; set; }
    public int? MaxStock { get; set; }
}