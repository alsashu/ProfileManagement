using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

namespace UMS.API.Tests;

public class ApplicationsControllerTests : IClassFixture<UMSWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ApplicationsControllerTests(UMSWebApplicationFactory factory)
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
    public async Task GetApplications_WithoutToken_Returns401()
    {
        var res = await _client.GetAsync("/api/applications");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task GetApplications_WithValidToken_ReturnsOk()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _client.GetAsync("/api/applications");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var apps = await res.Content.ReadFromJsonAsync<AppDto[]>();
        Assert.NotNull(apps);
        Assert.True(apps.Length >= 3);
    }

    [Fact]
    public async Task CreateApplication_ValidData_ReturnsOk()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var name = "TestApp_" + Guid.NewGuid().ToString("N")[..6];
        var res = await _client.PostAsJsonAsync("/api/applications", new { name, description = "Test" });

        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var app = await res.Content.ReadFromJsonAsync<AppDto>();
        Assert.NotNull(app);
        Assert.Equal(name, app.Name);
    }

    [Fact]
    public async Task CreateApplication_DuplicateName_MaySucceedOrConflict()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _client.PostAsJsonAsync("/api/applications", new { name = "RE", description = "Duplicate" });
        Assert.True(res.IsSuccessStatusCode || res.StatusCode == HttpStatusCode.Conflict || res.StatusCode == HttpStatusCode.BadRequest);
    }

    private record LoginResponse(string Token, object User);
    private record AppDto(int Id, string Name, string? Description, DateTime? CreatedAt);
}
