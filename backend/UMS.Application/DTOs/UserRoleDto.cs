namespace UMS.Application.DTOs;

public record CreateUserRoleDto(int UserId, int ApplicationId, int ProjectId, int RoleId);
public record UserRoleDto(int Id, int UserId, string UserName, int ApplicationId, string ApplicationName, int ProjectId, string ProjectName, int RoleId, string RoleName);
