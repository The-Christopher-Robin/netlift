using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using SearchApi.Controllers;
using Xunit;

namespace NetLift.Tests;

public class SearchApiTests : IClassFixture<WebApplicationFactory<SearchController>>
{
    private readonly HttpClient _client;

    public SearchApiTests(WebApplicationFactory<SearchController> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Search_WithQuery_ReturnsFilteredResults()
    {
        var response = await _client.GetAsync("/api/search?q=mouse");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<SearchApi.Models.SearchResponse>();
        Assert.NotNull(result);
        Assert.Equal("mouse", result.Query);
        Assert.True(result.TotalResults >= 1);
    }

    [Fact]
    public async Task Search_EmptyQuery_ReturnsAllResults()
    {
        var response = await _client.GetAsync("/api/search?q=");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<SearchApi.Models.SearchResponse>();
        Assert.NotNull(result);
        Assert.True(result.TotalResults >= 5);
    }

    [Fact]
    public async Task Suggest_ReturnsMatchingSuggestions()
    {
        var response = await _client.GetAsync("/api/search/suggest?q=Wire");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<SearchApi.Models.SuggestResponse>();
        Assert.NotNull(result);
        Assert.Contains("Wireless Mouse", result.Suggestions);
    }
}
