using __CODE__.Domain.Common.Guards;

namespace __CODE__.Domain.ValueObjects;

public sealed record Money
{
    public const int CurrencyLength = 3;
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = Guard.NotNegative(amount, "price");
        Currency = Guard.NotEmpty(currency, "currency", CurrencyLength).ToUpperInvariant();
    }
}
