using __CODE__.Api.Responses;
using __CODE__.Application.DTOs.Products;
using __CODE__.Application.Features.Products.Commands.CreateProduct;
using __CODE__.Application.Features.Products.Commands.DeleteProduct;
using __CODE__.Application.Features.Products.Commands.UpdateProduct;
using __CODE__.Application.Features.Products.Queries.GetProductById;
using __CODE__.Application.Features.Products.Queries.ListProducts;
using MediatR;

namespace __CODE__.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", async (ISender sender, CancellationToken cancellationToken) =>
            TypedResults.Ok(ApiResponse.Ok(await sender.Send(new ListProductsQuery(), cancellationToken))));

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
            TypedResults.Ok(ApiResponse.Ok(await sender.Send(new GetProductByIdQuery(id), cancellationToken))))
            .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateProductRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            var command = new CreateProductCommand(request.Name, request.Price, request.Currency);
            var product = await sender.Send(command, cancellationToken);
            return TypedResults.Created($"/api/products/{product.Id}", ApiResponse.Created(product));
        }).Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:guid}", async (Guid id, UpdateProductRequest request, ISender sender, CancellationToken cancellationToken) =>
            TypedResults.Ok(ApiResponse.Ok(await sender.Send(
                new UpdateProductCommand(id, request.Name, request.Price, request.Currency), cancellationToken))))
            .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest)
            .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            await sender.Send(new DeleteProductCommand(id), cancellationToken);
            return TypedResults.Ok(ApiResponse.Ok<object?>(null));
        }).Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        return app;
    }
}
