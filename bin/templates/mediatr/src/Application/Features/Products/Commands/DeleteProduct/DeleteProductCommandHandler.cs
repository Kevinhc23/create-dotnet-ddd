using __CODE__.Application.Common.Exceptions;
using __CODE__.Domain.Repositories;
using MediatR;

namespace __CODE__.Application.Features.Products.Commands.DeleteProduct;

public sealed class DeleteProductCommandHandler(IProductRepository repository) : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Product", request.Id);
        await repository.DeleteAsync(product, cancellationToken);
    }
}
