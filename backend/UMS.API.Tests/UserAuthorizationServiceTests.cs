using Moq;
using UMS.Application.DTOs;
using UMS.Application.Interfaces;
using UMS.Application.Services;
using UMS.Domain.Entities;
using Xunit;

namespace UMS.API.Tests;

public class UserAuthorizationServiceTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IApplicationRepository> _appRepo = new();
    private readonly Mock<IUserRoleRepository> _userRoleRepo = new();
    private readonly Mock<ITokenService> _tokenService = new();

    private UserAuthorizationService CreateService() =>
        new(_userRepo.Object, _appRepo.Object, _userRoleRepo.Object, _tokenService.Object);

    [Fact]
    public async Task GetUserAuthorizationAsync_NullApp_ReturnsNull()
    {
        _appRepo.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((UmbrellaApplication?)null);
        _appRepo.Setup(x => x.GetByNameAsync(It.IsAny<string>())).ReturnsAsync((UmbrellaApplication?)null);

        var svc = CreateService();
        var result = await svc.GetUserAuthorizationAsync("999", "user@test.com");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetUserAuthorizationAsync_NullUser_ReturnsNull()
    {
        _appRepo.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(new UmbrellaApplication { Id = 1, Name = "App1" });
        _userRepo.Setup(x => x.GetByEmailAsync("unknown@test.com")).ReturnsAsync((User?)null);

        var svc = CreateService();
        var result = await svc.GetUserAuthorizationAsync("1", "unknown@test.com");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetUserAuthorizationAsync_ValidInput_ReturnsResponseWithToken()
    {
        var app = new UmbrellaApplication { Id = 1, Name = "RE" };
        var user = new User { Id = 1, Username = "test", Email = "test@test.com", UserType = "User" };
        var project = new Project { Id = 1, ProjectName = "proj1", ProjectCode = Guid.NewGuid().ToString(), ApplicationId = 1 };
        var role = new Role { Id = 1, RoleName = "Admin", ApplicationId = 1 };
        var userRoles = new List<UserRole>
        {
            new() { UserId = 1, ApplicationId = 1, ProjectId = 1, RoleId = 1, Project = project, Role = role }
        };

        _appRepo.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(app);
        _userRepo.Setup(x => x.GetByEmailAsync("test@test.com")).ReturnsAsync(user);
        _userRoleRepo.Setup(x => x.GetByUserIdWithDetailsAsync(1, 1)).ReturnsAsync(userRoles);
        _tokenService.Setup(x => x.GenerateToken(user)).Returns("jwt-token");

        var svc = CreateService();
        var result = await svc.GetUserAuthorizationAsync("1", "test@test.com");

        Assert.NotNull(result);
        Assert.Equal("1", result.Id);
        Assert.Equal("test", result.Username);
        Assert.Equal("test@test.com", result.Email);
        Assert.Equal("jwt-token", result.AuthorizationKey);
        Assert.Single(result.Roles);
        Assert.Equal("proj1", result.Roles[0].ProjectName);
        Assert.Equal("Admin", result.Roles[0].Role);
        Assert.Equal(project.ProjectCode, result.Roles[0].ProjectCode);
    }

    [Fact]
    public async Task GetUserAuthorizationAsync_UserWithoutRoles_ReturnsEmptyRoles()
    {
        _appRepo.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(new UmbrellaApplication { Id = 1, Name = "App1" });
        _userRepo.Setup(x => x.GetByEmailAsync("test@test.com")).ReturnsAsync(new User { Id = 1, Username = "test", Email = "test@test.com", UserType = "User" });
        _userRoleRepo.Setup(x => x.GetByUserIdWithDetailsAsync(1, 1)).ReturnsAsync(new List<UserRole>());
        _tokenService.Setup(x => x.GenerateToken(It.IsAny<User>())).Returns("jwt");

        var svc = CreateService();
        var result = await svc.GetUserAuthorizationAsync("1", "test@test.com");

        Assert.NotNull(result);
        Assert.Empty(result.Roles);
    }

    [Fact]
    public async Task GetUserAuthorizationAsync_ResolvesAppByName()
    {
        _appRepo.Setup(x => x.GetByNameAsync("RE")).ReturnsAsync(new UmbrellaApplication { Id = 1, Name = "RE" });
        _userRepo.Setup(x => x.GetByEmailAsync("test@test.com")).ReturnsAsync(new User { Id = 1, Username = "test", Email = "test@test.com", UserType = "User" });
        _userRoleRepo.Setup(x => x.GetByUserIdWithDetailsAsync(1, 1)).ReturnsAsync(new List<UserRole>());
        _tokenService.Setup(x => x.GenerateToken(It.IsAny<User>())).Returns("jwt");

        var svc = CreateService();
        var result = await svc.GetUserAuthorizationAsync("RE", "test@test.com");

        Assert.NotNull(result);
    }
}
