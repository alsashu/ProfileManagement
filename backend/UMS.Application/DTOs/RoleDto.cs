namespace UMS.Application.DTOs;

public record RoleDto(int Id, int ApplicationId, string RoleName, string? Description);
public record CreateRoleDto(int ApplicationId, string RoleName, string? Description);
