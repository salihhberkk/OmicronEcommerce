using OmicronECommerce.Domain.Entities;

namespace OmicronECommerce.Application.Interfaces;

public interface IProductRepository
{
    IQueryable<Product> Query();

    Task<Product?> GetByIdAsync(Guid id);

    Task<List<Product>> GetAllAsync();

    Task AddAsync(Product product);

    void Update(Product product);

    void Delete(Product product);
}