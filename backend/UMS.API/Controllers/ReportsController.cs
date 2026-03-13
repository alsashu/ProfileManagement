using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Infrastructure.Data;

namespace UMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "UMSAccess")]
public class ReportsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context) => _context = context;

    [HttpGet("user-access")]
    public async Task<IActionResult> GetUserAccessReport()
    {
        var users = await _context.Users
            .Select(u => new
            {
                User = u.Username,
                Email = u.Email,
                UserId = u.UserIdentifier,
                Applications = u.UserProjects
                    .Select(up => up.Project.Application.Name)
                    .Distinct()
                    .ToList(),
                Projects = u.UserProjects
                    .Select(up => up.Project.ProjectName)
                    .ToList(),
                Roles = u.UserRoles
                    .Select(ur => ur.Role.RoleName + " (" + ur.Application.Name + "/" + ur.Project.ProjectName + ")")
                    .ToList()
            })
            .ToListAsync();
        return Ok(users.Select(u => new
        {
            u.User,
            u.Email,
            u.UserId,
            Applications = string.Join(", ", u.Applications),
            Projects = string.Join(", ", u.Projects),
            Roles = string.Join("; ", u.Roles)
        }));
    }

    [HttpGet("project-access")]
    public async Task<IActionResult> GetProjectAccessReport()
    {
        var projects = await _context.Projects
            .Include(p => p.Application)
            .Include(p => p.UserProjects)
                .ThenInclude(up => up.User)
            .Include(p => p.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Select(p => new
            {
                Project = p.ProjectName,
                ProjectCode = p.ProjectCode,
                Application = p.Application.Name,
                AssignedUsers = p.UserProjects.Select(up => up.User.Username).ToList(),
                Roles = p.UserRoles.Select(ur => ur.Role.RoleName + ":" + ur.User.Username).Distinct().ToList()
            })
            .ToListAsync();
        return Ok(projects.Select(p => new
        {
            p.Project,
            p.ProjectCode,
            p.Application,
            AssignedUsers = string.Join(", ", p.AssignedUsers),
            Roles = string.Join("; ", p.Roles)
        }));
    }

    [HttpGet("role-assignment")]
    public async Task<IActionResult> GetRoleAssignmentReport()
    {
        var roles = await _context.Roles
            .Include(r => r.Application)
            .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
            .Select(r => new
            {
                Role = r.RoleName,
                Application = r.Application.Name,
                UsersAssigned = r.UserRoles.Select(ur => ur.User.Username).Distinct().ToList()
            })
            .ToListAsync();
        return Ok(roles.Select(r => new
        {
            r.Role,
            r.Application,
            UsersAssigned = string.Join(", ", r.UsersAssigned)
        }));
    }

    [HttpGet("audit-activity")]
    public async Task<IActionResult> GetAuditActivityReport()
    {
        var logs = await _context.AuditLogs
            .OrderByDescending(a => a.CreatedAt)
            .Take(500)
            .Select(a => new
            {
                a.Username,
                a.Action,
                a.Details,
                a.EntityType,
                a.CreatedAt
            })
            .ToListAsync();
        return Ok(logs);
    }
}
