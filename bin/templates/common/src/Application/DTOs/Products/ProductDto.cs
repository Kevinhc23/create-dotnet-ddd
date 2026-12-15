namespace __CODE__.Application.DTOs.Products;

public sealed record ProductDto(
    Guid Id, string Name, decimal Price, string Currency, DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt);
