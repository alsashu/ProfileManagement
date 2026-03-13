using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

namespace UMS.API.Tests;

public class RolesControllerTests : IClassFixture<UMSWebApplicationFactory>
{
    private readonly HttpClient _client;

    public RolesControllerTests(UMSWebApplicationFactory factory)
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
    public async Task GetRoles_WithoutToken_Returns401()
    {
        var res = await _client.GetAsync("/api/roles");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task GetRoles_WithValidToken_ReturnsOk()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _client.GetAsync("/api/roles");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var roles = await res.Content.ReadFromJsonAsync<RoleDto[]>();
        Assert.NotNull(roles);
        Assert.True(roles.Length >= 6);
    }

    [Fact]
    public async Task CreateRole_ValidData_ReturnsOk()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var name = "TestRole_" + Guid.NewGuid().ToString("N")[..6];
        var res = await _client.PostAsJsonAsync("/api/roles", new { applicationId = 1, roleName = name, description = "Test" });

        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var role = await res.Content.ReadFromJsonAsync<RoleDto>();
        Assert.NotNull(role);
        Assert.Equal(name, role.RoleName);
    }

    private record LoginResponse(string Token, object User);
    private record RoleDto(int Id, int ApplicationId, string RoleName, string? Description);
}
