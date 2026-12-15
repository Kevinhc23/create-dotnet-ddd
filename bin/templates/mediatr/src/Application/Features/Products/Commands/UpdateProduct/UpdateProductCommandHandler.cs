using __CODE__.Application.Common.Exceptions;
using __CODE__.Application.Common.Mappings;
using __CODE__.Application.DTOs.Products;
using __CODE__.Domain.Repositories;
using __CODE__.Domain.ValueObjects;
using MediatR;

namespace __CODE__.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandHandler(IProductRepository repository)
    : IRequestHandler<UpdateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Product", request.Id);
        product.Update(request.Name, new Money(request.Price, request.Currency));
        await repository.UpdateAsync(product, cancellationToken);
        return product.ToDto();
    }
}
