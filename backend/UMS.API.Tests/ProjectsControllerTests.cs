using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

namespace UMS.API.Tests;

public class ProjectsControllerTests : IClassFixture<UMSWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProjectsControllerTests(UMSWebApplicationFactory factory)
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
    public async Task GetProjects_WithoutToken_Returns401()
    {
        var res = await _client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task GetProjects_WithValidToken_ReturnsOk()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _client.GetAsync("/api/projects");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var projects = await res.Content.ReadFromJsonAsync<ProjectDto[]>();
        Assert.NotNull(projects);
        Assert.True(projects.Length >= 5);
    }

    [Fact]
    public async Task CreateProject_ValidData_ReturnsOk()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var name = "proj_" + Guid.NewGuid().ToString("N")[..6];
        var res = await _client.PostAsJsonAsync("/api/projects", new { applicationId = 1, projectName = name, description = "Test" });

        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var proj = await res.Content.ReadFromJsonAsync<ProjectDto>();
        Assert.NotNull(proj);
        Assert.Equal(name, proj.ProjectName);
        Assert.NotNull(proj.ProjectCode);
    }

    private record LoginResponse(string Token, object User);
    private record ProjectDto(int Id, int ApplicationId, string ProjectName, string ProjectCode, string? Description);
}
