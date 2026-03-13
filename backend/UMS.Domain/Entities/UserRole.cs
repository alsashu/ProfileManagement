namespace UMS.Domain.Entities;

public class UserRole
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ApplicationId { get; set; }
    public int ProjectId { get; set; }
    public int RoleId { get; set; }

    public User User { get; set; } = null!;
    public UmbrellaApplication Application { get; set; } = null!;
    public Project Project { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
