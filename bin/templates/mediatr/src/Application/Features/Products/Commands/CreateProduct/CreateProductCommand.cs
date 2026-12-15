using __CODE__.Application.DTOs.Products;
using MediatR;

namespace __CODE__.Application.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(string Name, decimal Price, string Currency) : IRequest<ProductDto>;
