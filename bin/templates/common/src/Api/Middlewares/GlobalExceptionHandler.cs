using __CODE__.Application.Common.Exceptions;
using __CODE__.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace __CODE__.Api.Middlewares;

public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        // Solo se expone el mensaje de los errores esperados; un 500 nunca incluye detalles internos.
        var (status, detail) = exception switch
        {
            BadHttpRequestException badRequest => (badRequest.StatusCode, (string?)null),
            DomainException => (StatusCodes.Status400BadRequest, exception.Message),
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            _ => (StatusCodes.Status500InternalServerError, null)
        };
        if (status >= StatusCodes.Status500InternalServerError) logger.LogError(exception, "Excepción no controlada");
        else logger.LogWarning("Petición rechazada ({Status}): {Message}", status, exception.Message);

        context.Response.StatusCode = status;
        return problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = { Status = status, Detail = detail }
        });
    }
}
