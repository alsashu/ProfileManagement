using Microsoft.EntityFrameworkCore;
using UMS.Domain.Entities;

namespace UMS.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<UmbrellaApplication> Applications => Set<UmbrellaApplication>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserProject> UserProjects => Set<UserProject>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UmbrellaApplication>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(100);
            e.Property(x => x.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<Role>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.RoleName).HasMaxLength(100);
            e.HasOne(x => x.Application).WithMany(a => a.Roles).HasForeignKey(x => x.ApplicationId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Project>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ProjectCode).HasMaxLength(36);
            e.HasIndex(x => x.ProjectCode).IsUnique();
            e.Property(x => x.ProjectName).HasMaxLength(200);
            e.HasOne(x => x.Application).WithMany(a => a.Projects).HasForeignKey(x => x.ApplicationId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Username).HasMaxLength(100);
            e.Property(x => x.Email).HasMaxLength(200);
            e.Property(x => x.UserIdentifier).HasMaxLength(100);
            e.HasIndex(x => x.Username).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<UserProject>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.UserProjects).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Project).WithMany(p => p.UserProjects).HasForeignKey(x => x.ProjectId);
            e.HasIndex(x => new { x.UserId, x.ProjectId }).IsUnique();
        });

        modelBuilder.Entity<UserRole>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.UserRoles).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Application).WithMany(a => a.UserRoles).HasForeignKey(x => x.ApplicationId);
            e.HasOne(x => x.Project).WithMany(p => p.UserRoles).HasForeignKey(x => x.ProjectId);
            e.HasOne(x => x.Role).WithMany(r => r.UserRoles).HasForeignKey(x => x.RoleId);
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Action).HasMaxLength(100);
            e.Property(x => x.EntityType).HasMaxLength(50);
        });

        modelBuilder.Entity<SystemSetting>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Category).HasMaxLength(50);
            e.Property(x => x.Key).HasMaxLength(100);
            e.HasIndex(x => new { x.Category, x.Key }).IsUnique();
        });
    }
}
