using __CODE__.Application.Common.Mappings;
using __CODE__.Application.DTOs.Products;
using __CODE__.Domain.Repositories;
using MediatR;

namespace __CODE__.Application.Features.Products.Queries.ListProducts;

public sealed class ListProductsQueryHandler(IProductRepository repository)
    : IRequestHandler<ListProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(ListProductsQuery request, CancellationToken cancellationToken) =>
        [.. (await repository.ListAsync(cancellationToken)).Select(product => product.ToDto())];
}
