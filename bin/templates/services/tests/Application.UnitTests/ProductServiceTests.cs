using __CODE__.Application.Common.Exceptions;
using __CODE__.Application.DTOs.Products;
using __CODE__.Application.Services;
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
}
