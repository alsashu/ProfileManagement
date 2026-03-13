namespace UMS.Domain.Entities;

public class UmbrellaApplication
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Role> Roles { get; set; } = new List<Role>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
