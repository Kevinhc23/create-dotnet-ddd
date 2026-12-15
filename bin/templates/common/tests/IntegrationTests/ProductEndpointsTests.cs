using System.Net;
using System.Net.Http.Json;
using __CODE__.Application.DTOs.Products;
using Xunit;

namespace __CODE__.IntegrationTests;

public class ProductEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Product_CanBeCreatedReadUpdatedAndDeleted()
    {
        var create = await _client.PostAsJsonAsync("/api/products", new CreateProductRequest("Teclado", 10, "USD"));
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = (await create.Content.ReadFromJsonAsync<ProductDto>())!;
        var path = $"/api/products/{created.Id}";

        var update = await _client.PutAsJsonAsync(path, new UpdateProductRequest("Ratón", 20, "PEN"));
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var stored = (await _client.GetFromJsonAsync<ProductDto>(path))!;
        Assert.Equal(("Ratón", 20m, "PEN"), (stored.Name, stored.Price, stored.Currency));
        Assert.Contains((await _client.GetFromJsonAsync<List<ProductDto>>("/api/products"))!, p => p.Id == created.Id);

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(path)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(path)).StatusCode);
    }

    [Fact]
    public async Task InvalidProduct_ReturnsBadRequestWithReason()
    {
        var response = await _client.PostAsJsonAsync("/api/products", new CreateProductRequest("", 10, "USD"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("name", await response.Content.ReadAsStringAsync());
    }
}
