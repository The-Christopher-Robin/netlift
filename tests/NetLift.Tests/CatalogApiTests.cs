using System.Net;
using System.Net.Http.Json;
using CatalogApi.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace NetLift.Tests;

public class CatalogApiTests : IClassFixture<WebApplicationFactory<CatalogController>>
{
    private readonly HttpClient _client;

    public CatalogApiTests(WebApplicationFactory<CatalogController> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetCatalog_ReturnsOkWithProducts()
    {
        var response = await _client.GetAsync("/api/catalog");
        response.EnsureSuccessStatusCode();

        var products = await response.Content.ReadFromJsonAsync<List<CatalogApi.Models.Product>>();
        Assert.NotNull(products);
        Assert.True(products.Count >= 3);
    }

    [Fact]
    public async Task GetCatalogById_ExistingProduct_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/catalog/prod-001");
        response.EnsureSuccessStatusCode();

        var product = await response.Content.ReadFromJsonAsync<CatalogApi.Models.Product>();
        Assert.NotNull(product);
        Assert.Equal("prod-001", product.Id);
        Assert.Equal("Wireless Mouse", product.Name);
    }

    [Fact]
    public async Task GetCatalogById_NonExistent_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/catalog/nonexistent");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostCatalog_CreatesProduct_ReturnsCreated()
    {
        var request = new CatalogApi.Models.CreateProductRequest
        {
            Name = "Test Widget",
            Description = "A test product",
            Price = 19.99m,
            Category = "Test",
            StockQuantity = 50
        };

        var response = await _client.PostAsJsonAsync("/api/catalog", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<CatalogApi.Models.Product>();
        Assert.NotNull(created);
        Assert.Equal("Test Widget", created.Name);
    }

    [Fact]
    public async Task HealthCheck_ReturnsOk()
    {
        var response = await _client.GetAsync("/healthz");
        response.EnsureSuccessStatusCode();
    }
}
