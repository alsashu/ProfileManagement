namespace UMS.Domain.Entities;

public class UserProject
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProjectId { get; set; }

    public User User { get; set; } = null!;
    public Project Project { get; set; } = null!;
}
