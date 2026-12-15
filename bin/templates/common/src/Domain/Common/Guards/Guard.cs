using __CODE__.Domain.Exceptions;

namespace __CODE__.Domain.Common.Guards;

public static class Guard
{
    public static string NotEmpty(string? value, string name, int maxLength)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed)) throw new DomainException($"'{name}' es obligatorio.");
        if (trimmed.Length > maxLength) throw new DomainException($"'{name}' admite como máximo {maxLength} caracteres.");
        return trimmed;
    }

    public static decimal NotNegative(decimal value, string name) =>
        value >= 0 ? value : throw new DomainException($"'{name}' no puede ser negativo.");
}
