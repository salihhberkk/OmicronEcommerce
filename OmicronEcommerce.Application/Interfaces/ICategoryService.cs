using OmicronECommerce.Application.Categories.DTOs;

namespace OmicronECommerce.Application.Interfaces;

public interface ICategoryService
{
    Task<Guid> CreateAsync(CreateCategoryRequest request);
    Task<List<CategoryDto>> GetAllAsync();
    Task<CategoryDto?> GetByIdAsync(Guid id);
    Task UpdateAsync(Guid id, UpdateCategoryRequest request);
    Task DeleteAsync(Guid id, bool deleteProducts);
}