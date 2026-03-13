namespace UMS.Application.DTOs;

public record ProjectDto(int Id, int ApplicationId, string ProjectCode, string ProjectName, string? Description);
public record CreateProjectDto(int ApplicationId, string ProjectName, string? Description);
public record UpdateProjectDto(int ApplicationId, string ProjectName, string? Description);
