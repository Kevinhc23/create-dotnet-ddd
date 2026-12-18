using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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
    public async Task UnhandledException_ReturnsContractWithoutInternalMessage()
    {
        var response = await GetHealthThrowing(new InvalidOperationException("detalle interno"));
        var raw = await response.Content.ReadAsStringAsync();
        var body = JsonDocument.Parse(raw).RootElement;

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(500, body.GetProperty("code").GetInt32());
        Assert.Equal("Error interno del servidor", body.GetProperty("message").GetString());
        Assert.False(body.TryGetProperty("error", out _));
        Assert.DoesNotContain("detalle interno", raw);
    }

    [Fact]
    public async Task BadRequestException_KeepsItsStatusCode()
    {
        var response = await GetHealthThrowing(new BadHttpRequestException("petición mal formada"));
        var body = (await response.Content.ReadFromJsonAsync<JsonElement>());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, body.GetProperty("code").GetInt32());
        Assert.Equal("Solicitud inválida", body.GetProperty("message").GetString());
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
