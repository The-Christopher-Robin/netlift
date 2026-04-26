using System.Net.Http.Json;
using GatewayApi.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace NetLift.Tests;

public class GatewayApiTests : IClassFixture<WebApplicationFactory<GatewayController>>
{
    private readonly HttpClient _client;

    public GatewayApiTests(WebApplicationFactory<GatewayController> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetRoutes_ReturnsAllRoutes()
    {
        var response = await _client.GetAsync("/api/gateway/routes");
        response.EnsureSuccessStatusCode();

        var routes = await response.Content.ReadFromJsonAsync<List<GatewayApi.Models.RouteConfig>>();
        Assert.NotNull(routes);
        Assert.Equal(8, routes.Count);
    }

    [Fact]
    public async Task GetHealth_ReturnsHealthForAllServices()
    {
        var response = await _client.GetAsync("/api/gateway/health");
        response.EnsureSuccessStatusCode();

        var healthStatuses = await response.Content.ReadFromJsonAsync<List<GatewayApi.Models.HealthStatus>>();
        Assert.NotNull(healthStatuses);
        Assert.All(healthStatuses, h => Assert.Equal("healthy", h.Status));
    }
}
