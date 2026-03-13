namespace UMS.Domain.Entities;

public class Role
{
    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }

    public UmbrellaApplication Application { get; set; } = null!;
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
