using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UMS.Domain.Entities;

namespace UMS.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Always ensure superadmin exists
        var superAdmin = await context.Users.FirstOrDefaultAsync(u => u.Username == "superadmin");
        if (superAdmin == null)
        {
            superAdmin = new User
            {
                Username = "superadmin",
                Email = "superadmin@ums.local",
                UserIdentifier = "SA-001",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Super@123", 12),
                Status = "Active",
                UserType = "SuperAdmin"
            };
            context.Users.Add(superAdmin);
            await context.SaveChangesAsync();
        }

        if (await context.Applications.AnyAsync()) return;

        var re = new UmbrellaApplication { Name = "RE", Description = "RE Application" };
        var rv = new UmbrellaApplication { Name = "RV", Description = "RV Application" };
        var qob = new UmbrellaApplication { Name = "QoB", Description = "QoB Application" };

        context.Applications.AddRange(re, rv, qob);
        await context.SaveChangesAsync();

        var reRoles = new[]
        {
            new Role { ApplicationId = re.Id, RoleName = "Admin", Description = "RE Admin" },
            new Role { ApplicationId = re.Id, RoleName = "Installer", Description = "RE Installer" },
            new Role { ApplicationId = re.Id, RoleName = "Designer", Description = "RE Designer" }
        };
        var rvRoles = new[]
        {
            new Role { ApplicationId = rv.Id, RoleName = "Administrator", Description = "RV Administrator" },
            new Role { ApplicationId = rv.Id, RoleName = "Verifier", Description = "RV Verifier" },
            new Role { ApplicationId = rv.Id, RoleName = "Engineer", Description = "RV Engineer" }
        };

        context.Roles.AddRange(reRoles);
        context.Roles.AddRange(rvRoles);
        await context.SaveChangesAsync();

        var projects = new[]
        {
            new Project { ApplicationId = re.Id, ProjectCode = Guid.NewGuid().ToString(), ProjectName = "proj001", Description = "RE Project 1" },
            new Project { ApplicationId = re.Id, ProjectCode = Guid.NewGuid().ToString(), ProjectName = "proj002", Description = "RE Project 2" },
            new Project { ApplicationId = re.Id, ProjectCode = Guid.NewGuid().ToString(), ProjectName = "proj003", Description = "RE Project 3" },
            new Project { ApplicationId = rv.Id, ProjectCode = Guid.NewGuid().ToString(), ProjectName = "pro-1", Description = "RV Project 1" },
            new Project { ApplicationId = rv.Id, ProjectCode = Guid.NewGuid().ToString(), ProjectName = "pro-2", Description = "RV Project 2" }
        };
        context.Projects.AddRange(projects);
        await context.SaveChangesAsync();

        if (!await context.SystemSettings.AnyAsync())
        {
            var defaultSettings = new[]
            {
                new SystemSetting { Category = "General", Key = "SystemName", Value = "UMS" },
                new SystemSetting { Category = "General", Key = "DefaultTimezone", Value = "UTC" },
                new SystemSetting { Category = "Security", Key = "TokenExpiryHours", Value = "8" },
                new SystemSetting { Category = "Security", Key = "SessionTimeoutMinutes", Value = "30" },
                new SystemSetting { Category = "User", Key = "DefaultUserStatus", Value = "Active" },
                new SystemSetting { Category = "User", Key = "EmailNotifications", Value = "true" },
            };
            context.SystemSettings.AddRange(defaultSettings);
            await context.SaveChangesAsync();
        }
    }
}
