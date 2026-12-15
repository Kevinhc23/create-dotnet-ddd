using __CODE__.Domain.Entities;
using __CODE__.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace __CODE__.Infrastructure.Persistence.Repositories;

public sealed class EfProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken = default) =>
        await context.Products.AsNoTracking().OrderBy(product => product.CreatedAt).ToListAsync(cancellationToken);

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Products.FirstOrDefaultAsync(product => product.Id == id, cancellationToken);

    public async Task AddAsync(Product entity, CancellationToken cancellationToken = default)
    {
        context.Products.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Product entity, CancellationToken cancellationToken = default)
    {
        context.Products.Update(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Product entity, CancellationToken cancellationToken = default)
    {
        context.Products.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
    }
}
