using System.Net;
using System.Net.Http.Json;
using System.Text;
using __CODE__.Api.Responses;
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
        var created = (await create.Content.ReadFromJsonAsync<ApiResponse<ProductDto>>())!;
        Assert.Equal(201, created.Code);
        Assert.Null(created.Error);
        var path = $"/api/products/{created.Data!.Id}";

        var update = await _client.PutAsJsonAsync(path, new UpdateProductRequest("Ratón", 20, "PEN"));
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var stored = (await _client.GetFromJsonAsync<ApiResponse<ProductDto>>(path))!;
        Assert.Equal(200, stored.Code);
        Assert.Equal(("Ratón", 20m, "PEN"), (stored.Data!.Name, stored.Data.Price, stored.Data.Currency));
        var list = (await _client.GetFromJsonAsync<ApiResponse<List<ProductDto>>>("/api/products"))!;
        Assert.Contains(list.Data!, p => p.Id == created.Data.Id);

        var delete = await _client.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        var deleted = (await delete.Content.ReadFromJsonAsync<ApiResponse<object>>())!;
        Assert.Equal(200, deleted.Code);
        Assert.Null(deleted.Data);
        Assert.Null(deleted.Error);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(path)).StatusCode);
    }

    [Fact]
    public async Task InvalidProduct_ReturnsBadRequestWithReason()
    {
        var response = await _client.PostAsJsonAsync("/api/products", new CreateProductRequest("", 10, "USD"));
        var body = (await response.Content.ReadFromJsonAsync<ApiResponse<object>>())!;

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, body.Code);
        Assert.Contains("name", Assert.Single(body.Error!));
    }

    [Fact]
    public async Task MissingProduct_ReturnsNotFoundWithReason()
    {
        var response = await _client.GetAsync($"/api/products/{Guid.NewGuid()}");
        var body = (await response.Content.ReadFromJsonAsync<ApiResponse<object>>())!;

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(404, body.Code);
        Assert.Single(body.Error!);
    }

    [Fact]
    public async Task List_WhenEmpty_ReturnsEmptyArray()
    {
        using var empty = new ApiFactory();
        var response = await empty.CreateClient().GetFromJsonAsync<ApiResponse<List<ProductDto>>>("/api/products");

        Assert.Empty(response!.Data!);
    }

    [Fact]
    public async Task MalformedJson_ReturnsBadRequestContract()
    {
        var response = await _client.PostAsync("/api/products", new StringContent("{", Encoding.UTF8, "application/json"));
        var body = (await response.Content.ReadFromJsonAsync<ApiResponse<object>>())!;

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, body.Code);
    }
}
