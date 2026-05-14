using Microsoft.EntityFrameworkCore;
using OmicronECommerce.Application.Interfaces;
using OmicronECommerce.Application.Products.DTOs;
using OmicronECommerce.Domain.Entities;

namespace OmicronECommerce.Application.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateAsync(CreateProductRequest request)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);

        if (category == null)
            throw new Exception("Category not found.");

        var product = new Product(
            request.Title,
            request.Description,
            request.CategoryId,
            request.StockQuantity);

        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return product.Id;
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();

        return products.Select(MapToDto).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return null;

        return MapToDto(product);
    }

    public async Task UpdateAsync(Guid id, UpdateProductRequest request)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            throw new Exception("Product not found.");

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);

        if (category == null)
            throw new Exception("Category not found.");

        product.Update(
            request.Title,
            request.Description,
            request.CategoryId,
            request.StockQuantity);

        _productRepository.Update(product);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            throw new Exception("Product not found.");

        _productRepository.Delete(product);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MakeLiveAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            throw new Exception("Product not found.");

        if (product.Category == null)
            throw new Exception("Category not found.");

        product.MakeLive(product.Category);

        _productRepository.Update(product);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MakePassiveAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            throw new Exception("Product not found.");

        product.MakePassive();

        _productRepository.Update(product);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<List<ProductDto>> FilterAsync(ProductFilterRequest request)
    {
        var query = _productRepository.Query();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();

            query = query.Where(x =>
                x.Title.ToLower().Contains(search) ||
                x.Description.ToLower().Contains(search) ||
                x.Category.Name.ToLower().Contains(search));
        }

        if (request.MinStock.HasValue)
            query = query.Where(x => x.StockQuantity >= request.MinStock.Value);

        if (request.MaxStock.HasValue)
            query = query.Where(x => x.StockQuantity <= request.MaxStock.Value);

        var products = await query.ToListAsync();

        return products.Select(MapToDto).ToList();
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Title = product.Title,
            Description = product.Description,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name,
            StockQuantity = product.StockQuantity,
            IsLive = product.IsLive,
            RowVersion = product.RowVersion == null
                ? string.Empty
                : Convert.ToBase64String(product.RowVersion)
        };
    }
}