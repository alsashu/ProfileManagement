using UMS.Application.DTOs;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;

namespace UMS.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserProjectRepository _userProjectRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IApplicationRepository _applicationRepository;
    private readonly IRoleRepository _roleRepository;

    public UserService(
        IUserRepository userRepository,
        IUserProjectRepository userProjectRepository,
        IUserRoleRepository userRoleRepository,
        IProjectRepository projectRepository,
        IApplicationRepository applicationRepository,
        IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _userProjectRepository = userProjectRepository;
        _userRoleRepository = userRoleRepository;
        _projectRepository = projectRepository;
        _applicationRepository = applicationRepository;
        _roleRepository = roleRepository;
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();
        var result = new List<UserDto>();

        foreach (var user in users)
        {
            var projectIds = await _userProjectRepository.GetProjectIdsByUserIdAsync(user.Id);
            var projects = new List<string>();
            foreach (var pid in projectIds)
            {
                var p = await _projectRepository.GetByIdAsync(pid);
                if (p != null) projects.Add(p.ProjectName);
            }

            var roleAssignments = (await _userRoleRepository.GetByUserIdAsync(user.Id))
                .Select(ur => new UserRoleAssignmentDto(ur.Id, "", "", "")).ToList();

            var userRoles = await _userRoleRepository.GetByUserIdAsync(user.Id);
            var assignments = new List<UserRoleAssignmentDto>();
            foreach (var ur in userRoles)
            {
                var app = await _applicationRepository.GetByIdAsync(ur.ApplicationId);
                var proj = await _projectRepository.GetByIdAsync(ur.ProjectId);
                var role = await _roleRepository.GetByIdAsync(ur.RoleId);
                assignments.Add(new UserRoleAssignmentDto(ur.Id,
                    app?.Name ?? "",
                    proj?.ProjectName ?? "",
                    role?.RoleName ?? ""));
            }

            result.Add(new UserDto(user.Id, user.Username, user.Email, user.UserIdentifier,
                user.Status, user.CreatedAt, projects, assignments, user.UserType));
        }

        return result;
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return null;

        var projectIds = await _userProjectRepository.GetProjectIdsByUserIdAsync(user.Id);
        var projects = new List<string>();
        foreach (var pid in projectIds)
        {
            var p = await _projectRepository.GetByIdAsync(pid);
            if (p != null) projects.Add(p.ProjectName);
        }

        var userRoles = await _userRoleRepository.GetByUserIdAsync(user.Id);
        var assignments = new List<UserRoleAssignmentDto>();
        foreach (var ur in userRoles)
        {
            var app = await _applicationRepository.GetByIdAsync(ur.ApplicationId);
            var proj = await _projectRepository.GetByIdAsync(ur.ProjectId);
            var role = await _roleRepository.GetByIdAsync(ur.RoleId);
            assignments.Add(new UserRoleAssignmentDto(ur.Id,
                app?.Name ?? "",
                proj?.ProjectName ?? "",
                role?.RoleName ?? ""));
        }

        return new UserDto(user.Id, user.Username, user.Email, user.UserIdentifier,
            user.Status, user.CreatedAt, projects, assignments, user.UserType);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto, string currentUserType)
    {
        if (await _userRepository.GetByUsernameAsync(dto.Username) != null)
            throw new InvalidOperationException("Username already exists");
        if (await _userRepository.GetByEmailAsync(dto.Email) != null)
            throw new InvalidOperationException("Email already exists");

        var userType = dto.UserType ?? "User";
        if (userType != "User" && userType != "Admin")
            userType = "User";
        if (currentUserType != "SuperAdmin" && userType == "Admin")
            throw new UnauthorizedAccessException("Only Super Admin can create Admin users.");
        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            UserIdentifier = dto.UserIdentifier,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, 12),
            Status = "Active",
            UserType = userType
        };

        var created = await _userRepository.AddAsync(user);

        if (dto.ProjectIds.Count > 0)
        {
            var userProjects = dto.ProjectIds.Select(pid => new UserProject { UserId = created.Id, ProjectId = pid });
            await _userProjectRepository.AddRangeAsync(userProjects);
        }

        return (await GetByIdAsync(created.Id))!;
    }

    public async Task<UserDto?> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return null;

        user.Username = dto.Username;
        user.Email = dto.Email;
        user.UserIdentifier = dto.UserIdentifier;
        await _userRepository.UpdateAsync(user);

        await _userProjectRepository.DeleteByUserIdAsync(user.Id);
        if (dto.ProjectIds.Count > 0)
        {
            var userProjects = dto.ProjectIds.Select(pid => new UserProject { UserId = user.Id, ProjectId = pid });
            await _userProjectRepository.AddRangeAsync(userProjects);
        }

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return false;

        await _userProjectRepository.DeleteByUserIdAsync(user.Id);
        await _userRepository.DeleteAsync(user);
        return true;
    }
}
