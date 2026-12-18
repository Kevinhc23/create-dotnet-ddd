using __CODE__.Api.Responses;
using __CODE__.Application.DTOs.Products;
using __CODE__.Application.Services;

namespace __CODE__.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", async (IProductService service, CancellationToken cancellationToken) =>
            TypedResults.Ok(ApiResponse.Ok(await service.ListAsync(cancellationToken))));

        group.MapGet("/{id:guid}", async (Guid id, IProductService service, CancellationToken cancellationToken) =>
            TypedResults.Ok(ApiResponse.Ok(await service.GetByIdAsync(id, cancellationToken))))
            .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateProductRequest request, IProductService service, CancellationToken cancellationToken) =>
        {
            var product = await service.CreateAsync(request, cancellationToken);
            return TypedResults.Created($"/api/products/{product.Id}", ApiResponse.Created(product));
        }).Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:guid}", async (Guid id, UpdateProductRequest request, IProductService service, CancellationToken cancellationToken) =>
            TypedResults.Ok(ApiResponse.Ok(await service.UpdateAsync(id, request, cancellationToken))))
            .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest)
            .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", async (Guid id, IProductService service, CancellationToken cancellationToken) =>
        {
            await service.DeleteAsync(id, cancellationToken);
            return TypedResults.Ok(ApiResponse.Ok<object?>(null));
        }).Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        return app;
    }
}
