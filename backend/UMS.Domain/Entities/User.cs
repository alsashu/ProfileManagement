namespace UMS.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserIdentifier { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public string UserType { get; set; } = "Admin"; // SuperAdmin | Admin
    public string? ResetToken { get; set; }
    public DateTime? ResetTokenExpires { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<UserProject> UserProjects { get; set; } = new List<UserProject>();
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
