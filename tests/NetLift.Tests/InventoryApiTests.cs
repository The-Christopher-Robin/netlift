using System.Net;
using System.Net.Http.Json;
using InventoryApi.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace NetLift.Tests;

public class InventoryApiTests : IClassFixture<WebApplicationFactory<InventoryController>>
{
    private readonly HttpClient _client;

    public InventoryApiTests(WebApplicationFactory<InventoryController> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetInventory_ReturnsAllItems()
    {
        var response = await _client.GetAsync("/api/inventory");
        response.EnsureSuccessStatusCode();

        var items = await response.Content.ReadFromJsonAsync<List<InventoryApi.Models.InventoryItem>>();
        Assert.NotNull(items);
        Assert.True(items.Count >= 3);
    }

    [Fact]
    public async Task GetInventoryBySku_ExistingSku_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/inventory/SKU-001");
        response.EnsureSuccessStatusCode();

        var item = await response.Content.ReadFromJsonAsync<InventoryApi.Models.InventoryItem>();
        Assert.NotNull(item);
        Assert.Equal("Wireless Mouse", item.ProductName);
    }

    [Fact]
    public async Task GetInventoryBySku_NonExistent_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/inventory/INVALID");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
