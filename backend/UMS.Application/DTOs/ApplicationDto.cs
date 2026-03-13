namespace UMS.Application.DTOs;

public record ApplicationDto(int Id, string Name, string? Description, DateTime CreatedAt);
public record CreateApplicationDto(string Name, string? Description);
public record UpdateApplicationDto(string Name, string? Description);
