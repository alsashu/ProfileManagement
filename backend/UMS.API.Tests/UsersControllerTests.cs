using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

namespace UMS.API.Tests;

public class UsersControllerTests : IClassFixture<UMSWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UsersControllerTests(UMSWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> GetAuthTokenAsync()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new { username = "superadmin", password = "Super@123" });
        res.EnsureSuccessStatusCode();
        var data = await res.Content.ReadFromJsonAsync<LoginResponse>();
        return data!.Token;
    }

    [Fact]
    public async Task GetUsers_WithoutToken_Returns401()
    {
        var res = await _client.GetAsync("/api/users");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task GetUsers_WithValidToken_ReturnsOk()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var users = await res.Content.ReadFromJsonAsync<object[]>();
        Assert.NotNull(users);
        Assert.True(users.Length >= 1);
    }

    [Fact]
    public async Task CreateUser_ValidData_ReturnsCreated()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createDto = new
        {
            username = "newuser_" + Guid.NewGuid().ToString("N")[..8],
            email = $"newuser{Guid.NewGuid():N}@test.com",
            userIdentifier = "NU-001",
            password = "Test@123",
            projectIds = Array.Empty<int>(),
            userType = "User"
        };

        var res = await _client.PostAsJsonAsync("/api/users", createDto);

        Assert.True(res.IsSuccessStatusCode);
        var user = await res.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(user);
        Assert.Equal(createDto.username, user.Username);
        Assert.Equal(createDto.email, user.Email);
    }

    [Fact]
    public async Task CreateUser_DuplicateUsername_ReturnsError()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createDto = new
        {
            username = "superadmin",
            email = "dup@test.com",
            userIdentifier = "DUP",
            password = "Test@123",
            projectIds = Array.Empty<int>(),
            userType = "User"
        };

        var res = await _client.PostAsJsonAsync("/api/users", createDto);

        Assert.True(res.StatusCode == HttpStatusCode.BadRequest || res.StatusCode == HttpStatusCode.InternalServerError);
    }

    private record LoginResponse(string Token, object User);
    private record UserDto(int Id, string Username, string Email, string UserIdentifier, string Status, DateTime CreatedAt, string[] AssignedProjects, object[] RoleAssignments, string UserType);
}
