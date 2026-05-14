using Microsoft.EntityFrameworkCore;
using OmicronECommerce.Application.Interfaces;
using OmicronECommerce.Domain.Entities;
using OmicronECommerce.Infrastructure.Persistence;

namespace OmicronECommerce.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly OmicronECommerceDbContext _context;

    public ProductRepository(OmicronECommerceDbContext context)
    {
        _context = context;
    }
    public IQueryable<Product> Query()
    {
        return _context.Products.Include(x => x.Category).AsQueryable();
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _context.Products
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(x => x.Category)
            .ToListAsync();
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }
}