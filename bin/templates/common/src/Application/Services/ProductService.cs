using __CODE__.Application.Common.Exceptions;
using __CODE__.Application.Common.Mappings;
using __CODE__.Application.DTOs.Products;
using __CODE__.Domain.Entities;
using __CODE__.Domain.Repositories;
using __CODE__.Domain.ValueObjects;

namespace __CODE__.Application.Services;

public sealed class ProductService(IProductRepository repository) : IProductService
{
    public async Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken = default) =>
        [.. (await repository.ListAsync(cancellationToken)).Select(product => product.ToDto())];

    public async Task<ProductDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        (await FindAsync(id, cancellationToken)).ToDto();

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = Product.Create(request.Name, new Money(request.Price, request.Currency));
        await repository.AddAsync(product, cancellationToken);
        return product.ToDto();
    }

    public async Task<ProductDto> UpdateAsync(
        Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await FindAsync(id, cancellationToken);
        product.Update(request.Name, new Money(request.Price, request.Currency));
        await repository.UpdateAsync(product, cancellationToken);
        return product.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        await repository.DeleteAsync(await FindAsync(id, cancellationToken), cancellationToken);

    private async Task<Product> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Product", id);
}
