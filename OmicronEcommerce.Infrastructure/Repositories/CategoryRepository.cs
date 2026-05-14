using Microsoft.EntityFrameworkCore;
using OmicronECommerce.Application.Interfaces;
using OmicronECommerce.Domain.Entities;
using OmicronECommerce.Infrastructure.Persistence;

namespace OmicronECommerce.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly OmicronECommerceDbContext _context;

    public CategoryRepository(OmicronECommerceDbContext context)
    {
        _context = context;
    }

    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _context.Categories
            .Include(x => x.Products)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }

    public void Update(Category category)
    {
        _context.Categories.Update(category);
    }

    public void Delete(Category category)
    {
        _context.Categories.Remove(category);
    }
}