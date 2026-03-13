using UMS.Application.DTOs;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;

namespace UMS.Application.Services;

public class UserAuthorizationService : IUserAuthorizationService
{
    private readonly IUserRepository _userRepository;
    private readonly IApplicationRepository _applicationRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly ITokenService _tokenService;

    public UserAuthorizationService(
        IUserRepository userRepository,
        IApplicationRepository applicationRepository,
        IUserRoleRepository userRoleRepository,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _applicationRepository = applicationRepository;
        _userRoleRepository = userRoleRepository;
        _tokenService = tokenService;
    }

    public async Task<UserAuthorizationResponse?> GetUserAuthorizationAsync(string appId, string emailId)
    {
        var app = await ResolveApplicationAsync(appId);
        if (app == null)
            return null;

        var user = await _userRepository.GetByEmailAsync(emailId.Trim());
        if (user == null)
            return null;

        var userRoles = await _userRoleRepository.GetByUserIdWithDetailsAsync(user.Id, app.Id);
        var roles = userRoles
            .Select(ur => new ProjectRoleDto(
                ur.Project?.ProjectName ?? "",
                ur.Project?.ProjectName ?? ur.ProjectId.ToString(),
                ur.Project?.ProjectCode ?? "",
                ur.Role?.RoleName ?? ""))
            .Where(r => !string.IsNullOrEmpty(r.ProjectName))
            .DistinctBy(r => (r.ProjectId, r.Role))
            .ToList();

        var token = _tokenService.GenerateToken(user);

        return new UserAuthorizationResponse(
            user.Id.ToString(),
            user.Username,
            user.Email,
            roles,
            token);
    }

    private async Task<UmbrellaApplication?> ResolveApplicationAsync(string appId)
    {
        if (string.IsNullOrWhiteSpace(appId))
            return null;
        if (int.TryParse(appId.Trim(), out var id))
            return await _applicationRepository.GetByIdAsync(id);
        return await _applicationRepository.GetByNameAsync(appId.Trim());
    }
}