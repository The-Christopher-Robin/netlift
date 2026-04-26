using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using UserApi.Controllers;
using Xunit;

namespace NetLift.Tests;

public class UserApiTests : IClassFixture<WebApplicationFactory<UsersController>>
{
    private readonly HttpClient _client;

    public UserApiTests(WebApplicationFactory<UsersController> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetUsers_ReturnsOkWithUsers()
    {
        var response = await _client.GetAsync("/api/users");
        response.EnsureSuccessStatusCode();

        var users = await response.Content.ReadFromJsonAsync<List<UserApi.Models.User>>();
        Assert.NotNull(users);
        Assert.True(users.Count >= 2);
    }

    [Fact]
    public async Task GetUserById_ExistingUser_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/users/usr-001");
        response.EnsureSuccessStatusCode();

        var user = await response.Content.ReadFromJsonAsync<UserApi.Models.User>();
        Assert.NotNull(user);
        Assert.Equal("jdoe", user.Username);
    }

    [Fact]
    public async Task PostUser_CreatesUser_ReturnsCreated()
    {
        var request = new UserApi.Models.CreateUserRequest
        {
            Username = "newuser",
            Email = "new@example.com",
            FullName = "New User",
            Role = "User"
        };

        var response = await _client.PostAsJsonAsync("/api/users", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
