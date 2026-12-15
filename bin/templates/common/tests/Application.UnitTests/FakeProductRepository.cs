using __CODE__.Domain.Entities;
using __CODE__.Domain.Repositories;

namespace __CODE__.Application.UnitTests;

internal sealed class FakeProductRepository : IProductRepository
{
    public List<Product> Items { get; } = [];

    public Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Product>>(Items);

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.Find(product => product.Id == id));

    public Task AddAsync(Product entity, CancellationToken cancellationToken = default)
    {
        Items.Add(entity);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product entity, CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task DeleteAsync(Product entity, CancellationToken cancellationToken = default)
    {
        Items.Remove(entity);
        return Task.CompletedTask;
    }
}
