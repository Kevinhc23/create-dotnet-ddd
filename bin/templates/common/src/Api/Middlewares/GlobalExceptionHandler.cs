using __CODE__.Api.Responses;
using __CODE__.Application.Common.Exceptions;
using __CODE__.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace __CODE__.Api.Middlewares;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        // Solo se expone el mensaje de los errores esperados; un 500 nunca incluye detalles internos.
        var (status, message, error) = exception switch
        {
            BadHttpRequestException badRequest => (badRequest.StatusCode, "Solicitud inválida", Array.Empty<string>()),
            DomainException => (StatusCodes.Status400BadRequest, "Solicitud inválida", new[] { exception.Message }),
            NotFoundException => (StatusCodes.Status404NotFound, "No encontrado", new[] { exception.Message }),
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor", Array.Empty<string>())
        };
        if (status >= StatusCodes.Status500InternalServerError) logger.LogError(exception, "Excepción no controlada");
        else logger.LogWarning("Petición rechazada ({Status}): {Message}", status, exception.Message);

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(ApiResponse.Fail(status, message, error), cancellationToken);
        return true;
    }
}
