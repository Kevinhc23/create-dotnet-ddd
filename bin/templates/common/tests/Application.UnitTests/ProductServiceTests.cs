using __CODE__.Application.Common.Exceptions;
using __CODE__.Application.DTOs.Products;
using __CODE__.Application.Services;
using __CODE__.Domain.Entities;
using __CODE__.Domain.Repositories;
using Xunit;

namespace __CODE__.Application.UnitTests;

public class ProductServiceTests
{
    private readonly FakeProductRepository _repository = new();

    [Fact]
    public async Task Create_StoresTheProduct()
    {
        var created = await new ProductService(_repository).CreateAsync(new CreateProductRequest("Teclado", 10, "USD"));

        Assert.Equal(created.Id, Assert.Single(_repository.Items).Id);
    }

    [Fact]
    public async Task GetById_WhenMissing_ThrowsNotFound() =>
        await Assert.ThrowsAsync<NotFoundException>(() => new ProductService(_repository).GetByIdAsync(Guid.NewGuid()));

    private sealed class FakeProductRepository : IProductRepository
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
}
