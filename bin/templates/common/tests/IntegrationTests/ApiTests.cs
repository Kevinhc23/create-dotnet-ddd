using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Xunit;

namespace __CODE__.IntegrationTests;

public class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/health")]
    [InlineData("/openapi/v1.json")]
    [InlineData("/swagger/index.html")]
    public async Task Endpoint_ReturnsOk(string path)
    {
        var response = await factory.CreateClient().GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UnhandledException_ReturnsProblemDetailsWithoutInternalMessage()
    {
        var response = await GetHealthThrowing(new InvalidOperationException("detalle interno"));
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain("detalle interno", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task BadRequestException_KeepsItsStatusCode()
    {
        var response = await GetHealthThrowing(new BadHttpRequestException("petición mal formada"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // Sustituye el servicio de health por uno que lanza, para probar el manejo de errores.
    private async Task<HttpResponseMessage> GetHealthThrowing(Exception exception)
    {
        using var failing = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton<HealthCheckService>(new ThrowingHealthCheckService(exception))));
        return await failing.CreateClient().GetAsync("/health");
    }

    private sealed class ThrowingHealthCheckService(Exception exception) : HealthCheckService
    {
        public override Task<HealthReport> CheckHealthAsync(
            Func<HealthCheckRegistration, bool>? predicate, CancellationToken cancellationToken = default)
            => throw exception;
    }
}
