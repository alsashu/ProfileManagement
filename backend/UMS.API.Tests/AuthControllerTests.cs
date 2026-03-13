using System.Net;
using System.Net.Http.Json;
using UMS.Application.DTOs;
using Xunit;

namespace UMS.API.Tests;

public class AuthControllerTests : IClassFixture<UMSWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(UMSWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithToken()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new { username = "superadmin", password = "Super@123" });

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var data = await res.Content.ReadFromJsonAsync<UMS.Application.DTOs.LoginResponse>();
        Assert.NotNull(data);
        Assert.NotNull(data.Token);
        Assert.NotNull(data.User);
        Assert.Equal("superadmin", data.User.Username);
        Assert.Equal("SuperAdmin", data.User.UserType);
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new { username = "superadmin", password = "wrong" });

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Login_InvalidUsername_ReturnsUnauthorized()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new { username = "nonexistent", password = "Super@123" });

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Login_EmptyUsername_ReturnsUnauthorized()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new { username = "", password = "Super@123" });

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Login_InvalidToken_Returns401()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/users");
        req.Headers.Add("Authorization", "Bearer invalid.jwt.token");
        var res = await _client.SendAsync(req);
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

}
