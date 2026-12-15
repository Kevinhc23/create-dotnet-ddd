using __CODE__.Domain.Common;
using __CODE__.Domain.Common.Guards;
using __CODE__.Domain.Events;
using __CODE__.Domain.ValueObjects;

namespace __CODE__.Domain.Entities;

public sealed class Product : AggregateRoot
{
    public const int NameMaxLength = 200;

    public string Name { get; private set; } = string.Empty;
    public Money Price { get; private set; } = null!;

    private Product() { }

    public static Product Create(string name, Money price)
    {
        var product = new Product { Name = Guard.NotEmpty(name, "name", NameMaxLength), Price = price };
        product.Raise(new ProductCreatedEvent(product.Id));
        return product;
    }

    public void Update(string name, Money price)
    {
        Name = Guard.NotEmpty(name, "name", NameMaxLength);
        Price = price;
        MarkAsUpdated();
    }
}
