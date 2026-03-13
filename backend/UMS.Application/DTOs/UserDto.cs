namespace UMS.Application.DTOs;

public record UserDto(
    int Id,
    string Username,
    string Email,
    string UserIdentifier,
    string Status,
    DateTime CreatedAt,
    List<string> AssignedProjects,
    List<UserRoleAssignmentDto> RoleAssignments,
    string UserType);

public record CreateUserDto(
    string Username,
    string Email,
    string UserIdentifier,
    string Password,
    List<int> ProjectIds,
    string UserType = "User");

public record UpdateUserDto(
    string Username,
    string Email,
    string UserIdentifier,
    List<int> ProjectIds);

public record UserRoleAssignmentDto(int Id, string ApplicationName, string ProjectName, string RoleName);
