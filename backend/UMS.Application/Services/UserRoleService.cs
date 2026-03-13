using UMS.Application.DTOs;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;

namespace UMS.Application.Services;

public class UserRoleService : IUserRoleService
{
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IUserProjectRepository _userProjectRepository;
    private readonly IApplicationRepository _applicationRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IUserRepository _userRepository;

    public UserRoleService(
        IUserRoleRepository userRoleRepository,
        IUserProjectRepository userProjectRepository,
        IApplicationRepository applicationRepository,
        IProjectRepository projectRepository,
        IRoleRepository roleRepository,
        IUserRepository userRepository)
    {
        _userRoleRepository = userRoleRepository;
        _userProjectRepository = userProjectRepository;
        _applicationRepository = applicationRepository;
        _projectRepository = projectRepository;
        _roleRepository = roleRepository;
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<UserRoleDto>> GetAllAsync()
    {
        var items = await _userRoleRepository.GetAllAsync();
        var result = new List<UserRoleDto>();

        foreach (var ur in items)
        {
            var user = await _userRepository.GetByIdAsync(ur.UserId);
            var app = await _applicationRepository.GetByIdAsync(ur.ApplicationId);
            var proj = await _projectRepository.GetByIdAsync(ur.ProjectId);
            var role = await _roleRepository.GetByIdAsync(ur.RoleId);
            result.Add(new UserRoleDto(ur.Id, ur.UserId, user?.Username ?? "",
                ur.ApplicationId, app?.Name ?? "", ur.ProjectId, proj?.ProjectName ?? "",
                ur.RoleId, role?.RoleName ?? ""));
        }
        return result;
    }

    public async Task<IEnumerable<UserRoleDto>> GetByUserIdAsync(int userId)
    {
        var items = await _userRoleRepository.GetByUserIdAsync(userId);
        var result = new List<UserRoleDto>();

        foreach (var ur in items)
        {
            var user = await _userRepository.GetByIdAsync(ur.UserId);
            var app = await _applicationRepository.GetByIdAsync(ur.ApplicationId);
            var proj = await _projectRepository.GetByIdAsync(ur.ProjectId);
            var role = await _roleRepository.GetByIdAsync(ur.RoleId);
            result.Add(new UserRoleDto(ur.Id, ur.UserId, user?.Username ?? "",
                ur.ApplicationId, app?.Name ?? "", ur.ProjectId, proj?.ProjectName ?? "",
                ur.RoleId, role?.RoleName ?? ""));
        }
        return result;
    }

    public async Task<UserRoleDto> AssignRoleAsync(CreateUserRoleDto dto)
    {
        var projectIds = await _userProjectRepository.GetProjectIdsByUserIdAsync(dto.UserId);
        if (!projectIds.Contains(dto.ProjectId))
            throw new InvalidOperationException("User is not assigned to this project");

        var roles = await _roleRepository.GetByApplicationIdAsync(dto.ApplicationId);
        if (!roles.Any(r => r.Id == dto.RoleId))
            throw new InvalidOperationException("Invalid role for application");

        var entity = new UserRole
        {
            UserId = dto.UserId,
            ApplicationId = dto.ApplicationId,
            ProjectId = dto.ProjectId,
            RoleId = dto.RoleId
        };
        await _userRoleRepository.AddAsync(entity);

        var user = await _userRepository.GetByIdAsync(dto.UserId);
        var app = await _applicationRepository.GetByIdAsync(dto.ApplicationId);
        var proj = await _projectRepository.GetByIdAsync(dto.ProjectId);
        var role = await _roleRepository.GetByIdAsync(dto.RoleId);

        return new UserRoleDto(entity.Id, entity.UserId, user?.Username ?? "",
            entity.ApplicationId, app?.Name ?? "", entity.ProjectId, proj?.ProjectName ?? "",
            entity.RoleId, role?.RoleName ?? "");
    }
}
