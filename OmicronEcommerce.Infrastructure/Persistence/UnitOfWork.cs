using OmicronECommerce.Application.Interfaces;

namespace OmicronECommerce.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly OmicronECommerceDbContext _context;

    public UnitOfWork(OmicronECommerceDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}