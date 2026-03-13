namespace UMS.Application.DTOs;

public record UserAuthorizationResponse(
    string Id,
    string Username,
    string Email,
    IReadOnlyList<ProjectRoleDto> Roles,
    string AuthorizationKey);

public record ProjectRoleDto(
    string ProjectName,
    string ProjectId,
    string ProjectCode,
    string Role);
