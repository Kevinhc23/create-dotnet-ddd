using System.Collections.Concurrent;
using __CODE__.Domain.Entities;
using __CODE__.Domain.Repositories;

namespace __CODE__.Infrastructure.Persistence.Repositories;

// Datos en memoria: se pierden al reiniciar la API.
public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly ConcurrentDictionary<Guid, Product> _products = new();

    public Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Product>>([.. _products.Values.OrderBy(product => product.CreatedAt)]);

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_products.GetValueOrDefault(id));

    public Task AddAsync(Product entity, CancellationToken cancellationToken = default)
    {
        _products[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product entity, CancellationToken cancellationToken = default) =>
        AddAsync(entity, cancellationToken);

    public Task DeleteAsync(Product entity, CancellationToken cancellationToken = default)
    {
        _products.TryRemove(entity.Id, out _);
        return Task.CompletedTask;
    }
}
