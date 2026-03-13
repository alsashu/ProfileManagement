namespace UMS.Domain.Entities;

public class Project
{
    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public string ProjectCode { get; set; } = string.Empty; // UUID, auto-generated
    public string ProjectName { get; set; } = string.Empty;
    public string? Description { get; set; }

    public UmbrellaApplication Application { get; set; } = null!;
    public ICollection<UserProject> UserProjects { get; set; } = new List<UserProject>();
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
