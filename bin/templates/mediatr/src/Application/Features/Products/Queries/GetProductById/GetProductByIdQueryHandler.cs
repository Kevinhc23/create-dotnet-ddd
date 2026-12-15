using __CODE__.Application.Common.Exceptions;
using __CODE__.Application.Common.Mappings;
using __CODE__.Application.DTOs.Products;
using __CODE__.Domain.Repositories;
using MediatR;

namespace __CODE__.Application.Features.Products.Queries.GetProductById;

public sealed class GetProductByIdQueryHandler(IProductRepository repository)
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken) =>
        (await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Product", request.Id)).ToDto();
}
