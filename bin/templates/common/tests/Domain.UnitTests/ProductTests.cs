using __CODE__.Domain.Entities;
using __CODE__.Domain.Events;
using __CODE__.Domain.Exceptions;
using __CODE__.Domain.ValueObjects;
using Xunit;

namespace __CODE__.Domain.UnitTests;

public class ProductTests
{
    [Fact]
    public void Create_RaisesProductCreatedEvent()
    {
        var product = Product.Create("Teclado", new Money(10, "usd"));

        Assert.Equal("USD", product.Price.Currency);
        var domainEvent = Assert.IsType<ProductCreatedEvent>(Assert.Single(product.DomainEvents));
        Assert.Equal(product.Id, domainEvent.ProductId);
    }

    [Fact]
    public void Create_WithoutName_Throws() =>
        Assert.Throws<DomainException>(() => Product.Create(" ", new Money(10, "USD")));

    [Fact]
    public void Money_WithNegativeAmount_Throws() =>
        Assert.Throws<DomainException>(() => new Money(-1, "USD"));
}
