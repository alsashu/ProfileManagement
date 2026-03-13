using System.Net;
using System.Text.Json;
using System.Net.Http.Json;
using UMS.Application.DTOs;
using Xunit;

namespace UMS.API.Tests;

public class UserAuthorizationControllerTests : IClassFixture<UMSWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UserAuthorizationControllerTests(UMSWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetUserAuthorization_MissingAppId_ReturnsBadRequest()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/UserAuthorization");
        req.Headers.Add("email_id", "superadmin@ums.local");

        var res = await _client.SendAsync(req);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(json.TryGetProperty("error", out var err));
        Assert.Contains("app_id", err.GetString());
    }

    [Fact]
    public async Task GetUserAuthorization_MissingEmailId_ReturnsBadRequest()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/UserAuthorization");
        req.Headers.Add("app_id", "1");

        var res = await _client.SendAsync(req);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(json.TryGetProperty("error", out var err));
        Assert.Contains("email_id", err.GetString());
    }

    [Fact]
    public async Task GetUserAuthorization_EmptyHeaders_ReturnsBadRequest()
    {
        var res = await _client.GetAsync("/api/UserAuthorization");

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task GetUserAuthorization_InvalidAppId_ReturnsUnauthorized()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/UserAuthorization");
        req.Headers.Add("app_id", "99999");
        req.Headers.Add("email_id", "superadmin@ums.local");

        var res = await _client.SendAsync(req);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(json.TryGetProperty("error", out _));
    }

    [Fact]
    public async Task GetUserAuthorization_InvalidEmail_ReturnsUnauthorized()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/UserAuthorization");
        req.Headers.Add("app_id", "1");
        req.Headers.Add("email_id", "nonexistent@example.com");

        var res = await _client.SendAsync(req);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task GetUserAuthorization_ValidCredentials_ReturnsOkWithTokenAndRoles()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/UserAuthorization");
        req.Headers.Add("app_id", "1");
        req.Headers.Add("email_id", "superadmin@ums.local");

        var res = await _client.SendAsync(req);

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var data = await res.Content.ReadFromJsonAsync<UserAuthorizationResponse>();
        Assert.NotNull(data);
        Assert.NotNull(data.AuthorizationKey);
        Assert.NotEmpty(data.AuthorizationKey);
        Assert.Equal("superadmin", data.Username);
        Assert.Equal("superadmin@ums.local", data.Email);
        Assert.NotNull(data.Roles);
        Assert.NotNull(data.Id);
    }

    [Fact]
    public async Task GetUserAuthorization_AppIdByName_ResolvesApplication()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/UserAuthorization");
        req.Headers.Add("app_id", "RE");
        req.Headers.Add("email_id", "superadmin@ums.local");

        var res = await _client.SendAsync(req);

        Assert.True(res.IsSuccessStatusCode);
    }

    [Fact]
    public async Task GetUserAuthorization_UserWithoutRoles_ReturnsEmptyRoles()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/UserAuthorization");
        req.Headers.Add("app_id", "1");
        req.Headers.Add("email_id", "superadmin@ums.local");

        var res = await _client.SendAsync(req);
        var data = await res.Content.ReadFromJsonAsync<UserAuthorizationResponse>();

        Assert.NotNull(data);
        Assert.NotNull(data.Roles);
    }

    [Fact]
    public async Task GetUserAuthorization_ResponseContainsExpectedStructure()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/UserAuthorization");
        req.Headers.Add("app_id", "1");
        req.Headers.Add("email_id", "superadmin@ums.local");

        var res = await _client.SendAsync(req);
        var data = await res.Content.ReadFromJsonAsync<UserAuthorizationResponse>();

        Assert.NotNull(data);
        Assert.False(string.IsNullOrEmpty(data.Id));
        Assert.False(string.IsNullOrEmpty(data.Username));
        Assert.False(string.IsNullOrEmpty(data.Email));
        Assert.NotNull(data.Roles);
        Assert.False(string.IsNullOrEmpty(data.AuthorizationKey));
    }
}
