using __CODE__.Application.DTOs.Products;
using __CODE__.Domain.Entities;

namespace __CODE__.Application.Common.Mappings;

public static class ProductMappings
{
    public static ProductDto ToDto(this Product product) => new(
        product.Id, product.Name, product.Price.Amount, product.Price.Currency, product.CreatedAt, product.UpdatedAt);
}
