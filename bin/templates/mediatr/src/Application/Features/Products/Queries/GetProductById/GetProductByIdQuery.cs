using __CODE__.Application.DTOs.Products;
using MediatR;

namespace __CODE__.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
