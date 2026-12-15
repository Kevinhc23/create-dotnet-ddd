namespace __CODE__.Application.DTOs.Products;

public sealed record CreateProductRequest(string Name, decimal Price, string Currency);
