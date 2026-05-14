using OmicronECommerce.Application.Products.DTOs;

namespace OmicronECommerce.Application.Interfaces;

public interface IProductService
{
    Task<Guid> CreateAsync(CreateProductRequest request);
    Task<List<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(Guid id);
    Task UpdateAsync(Guid id, UpdateProductRequest request);
    Task DeleteAsync(Guid id);
    Task MakeLiveAsync(Guid id);
    Task MakePassiveAsync(Guid id);
    Task<List<ProductDto>> FilterAsync(ProductFilterRequest request);
}