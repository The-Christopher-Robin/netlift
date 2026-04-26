using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OrderApi.Controllers;
using Xunit;

namespace NetLift.Tests;

public class OrderApiTests : IClassFixture<WebApplicationFactory<OrdersController>>
{
    private readonly HttpClient _client;

    public OrderApiTests(WebApplicationFactory<OrdersController> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetOrders_ReturnsOkWithOrders()
    {
        var response = await _client.GetAsync("/api/orders");
        response.EnsureSuccessStatusCode();

        var orders = await response.Content.ReadFromJsonAsync<List<OrderApi.Models.Order>>();
        Assert.NotNull(orders);
        Assert.NotEmpty(orders);
    }

    [Fact]
    public async Task GetOrderById_ExistingOrder_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/orders/ord-001");
        response.EnsureSuccessStatusCode();

        var order = await response.Content.ReadFromJsonAsync<OrderApi.Models.Order>();
        Assert.NotNull(order);
        Assert.Equal("ord-001", order.Id);
        Assert.Equal("Completed", order.Status);
    }

    [Fact]
    public async Task GetOrderById_NonExistent_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/orders/nonexistent");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostOrder_CreatesOrder_ReturnsCreated()
    {
        var request = new OrderApi.Models.CreateOrderRequest
        {
            CustomerId = "cust-test",
            Items = new List<OrderApi.Models.OrderItem>
            {
                new() { ProductId = "prod-001", ProductName = "Widget", Quantity = 2, UnitPrice = 10.00m }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/orders", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<OrderApi.Models.Order>();
        Assert.NotNull(created);
        Assert.Equal(20.00m, created.TotalAmount);
    }

    [Fact]
    public async Task HealthCheck_ReturnsOk()
    {
        var response = await _client.GetAsync("/healthz");
        response.EnsureSuccessStatusCode();
    }
}
