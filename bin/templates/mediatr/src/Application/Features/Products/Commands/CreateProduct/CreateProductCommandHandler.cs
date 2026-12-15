using __CODE__.Application.Common.Mappings;
using __CODE__.Application.DTOs.Products;
using __CODE__.Domain.Entities;
using __CODE__.Domain.Repositories;
using __CODE__.Domain.ValueObjects;
using MediatR;

namespace __CODE__.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(IProductRepository repository)
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = Product.Create(request.Name, new Money(request.Price, request.Currency));
        await repository.AddAsync(product, cancellationToken);
        return product.ToDto();
    }
}
