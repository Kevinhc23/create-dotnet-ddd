namespace __CODE__.Application.Common.Exceptions;

public sealed class NotFoundException(string resource, Guid id)
    : Exception($"No existe {resource} con id '{id}'.");
