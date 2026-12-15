using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace __CODE__.Application.Common.Behaviors;

// Se ejecuta alrededor de cada comando y consulta.
public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();
        var response = await next(cancellationToken);
        logger.LogInformation("{Request} completado en {Elapsed} ms",
            typeof(TRequest).Name, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        return response;
    }
}
