using __CODE__.Domain.Entities;
using __CODE__.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace __CODE__.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(product => product.Id);
        builder.Property(product => product.Id).ValueGeneratedNever();
        builder.Property(product => product.Name).HasMaxLength(Product.NameMaxLength).IsRequired();
        builder.ComplexProperty(product => product.Price, price =>
        {
            price.Property(money => money.Amount).HasPrecision(18, 2);
            price.Property(money => money.Currency).HasMaxLength(Money.CurrencyLength);
        });
        builder.Ignore(product => product.DomainEvents);
    }
}
