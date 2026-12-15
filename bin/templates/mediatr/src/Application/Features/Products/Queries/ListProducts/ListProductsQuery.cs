using __CODE__.Application.DTOs.Products;
using MediatR;

namespace __CODE__.Application.Features.Products.Queries.ListProducts;

public sealed record ListProductsQuery : IRequest<IReadOnlyList<ProductDto>>;
