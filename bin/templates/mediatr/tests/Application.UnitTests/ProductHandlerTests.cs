using __CODE__.Application.Common.Exceptions;
using __CODE__.Application.Features.Products.Commands.CreateProduct;
using __CODE__.Application.Features.Products.Queries.GetProductById;
using Xunit;

namespace __CODE__.Application.UnitTests;

public class ProductHandlerTests
{
    private readonly FakeProductRepository _repository = new();

    [Fact]
    public async Task Create_StoresTheProduct()
    {
        var handler = new CreateProductCommandHandler(_repository);

        var created = await handler.Handle(new CreateProductCommand("Teclado", 10, "USD"), CancellationToken.None);

        Assert.Equal(created.Id, Assert.Single(_repository.Items).Id);
    }

    [Fact]
    public async Task GetById_WhenMissing_ThrowsNotFound()
    {
        var handler = new GetProductByIdQueryHandler(_repository);

        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new GetProductByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
