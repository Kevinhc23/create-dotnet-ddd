using __CODE__.Application.DTOs.Products;
using MediatR;

namespace __CODE__.Application.Features.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(Guid Id, string Name, decimal Price, string Currency) : IRequest<ProductDto>;
