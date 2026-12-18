using System.Text.Json.Serialization;

namespace __CODE__.Api.Responses;

// Contrato único de toda respuesta de la API: código HTTP, mensaje, datos y, si hay fallos, la lista de errores.
public sealed record ApiResponse<T>(
    int Code,
    string Message,
    T? Data,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string[]? Error = null);

public static class ApiResponse
{
    public static ApiResponse<T> Ok<T>(T data, string message = "OK") => new(StatusCodes.Status200OK, message, data);

    public static ApiResponse<T> Created<T>(T data, string message = "Creado") => new(StatusCodes.Status201Created, message, data);

    public static ApiResponse<object> Fail(int code, string message, params string[] error) =>
        new(code, message, null, error.Length > 0 ? error : null);
}
