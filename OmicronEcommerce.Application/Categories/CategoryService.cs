using OmicronECommerce.Application.Categories.DTOs;
using OmicronECommerce.Application.Interfaces;
using OmicronECommerce.Domain.Entities;

namespace OmicronECommerce.Application.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateAsync(CreateCategoryRequest request)
    {
        var category = new Category(
            request.Name,
            request.MinimumStockQuantity);

        await _categoryRepository.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        return category.Id;
    }

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        return categories.Select(x => new CategoryDto
        {
            Id = x.Id,
            Name = x.Name,
            MinimumStockQuantity = x.MinimumStockQuantity
        }).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(Guid id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category is null)
            return null;

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            MinimumStockQuantity = category.MinimumStockQuantity
        };
    }

    public async Task UpdateAsync(Guid id, UpdateCategoryRequest request)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category is null)
            throw new Exception("Category not found");

        category.Update(
            request.Name,
            request.MinimumStockQuantity);

        _categoryRepository.Update(category);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id, bool deleteProducts)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category is null)
            throw new Exception("Category not found");

        if (category.Products.Any() && !deleteProducts)
            throw new Exception("Category has products");

        if (deleteProducts)
        {
            foreach (var product in category.Products)
            {
                _productRepository.Delete(product);
            }
        }

        _categoryRepository.Delete(category);

        await _unitOfWork.SaveChangesAsync();
    }
}