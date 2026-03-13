using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Infrastructure.Data;

namespace UMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "UMSAccess")]
public class AnalyticsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AnalyticsController(ApplicationDbContext context) => _context = context;

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var users = await _context.Users.CountAsync();
        var applications = await _context.Applications.CountAsync();
        var projects = await _context.Projects.CountAsync();
        var roles = await _context.Roles.CountAsync();
        return Ok(new { users, applications, projects, roles });
    }

    [HttpGet("user-growth")]
    public async Task<IActionResult> GetUserGrowth()
    {
        var data = await _context.Users
            .GroupBy(u => u.CreatedAt.Date)
            .Select(g => new { date = g.Key.ToString("yyyy-MM-dd"), count = g.Count() })
            .OrderBy(x => x.date)
            .ToListAsync();
        return Ok(data);
    }

    [HttpGet("project-distribution")]
    public async Task<IActionResult> GetProjectDistribution()
    {
        var byApp = await _context.Projects
            .GroupBy(p => p.ApplicationId)
            .Select(g => new { appId = g.Key, count = g.Count() })
            .ToListAsync();
        var appIds = byApp.Select(x => x.appId).Distinct().ToList();
        var apps = await _context.Applications.Where(a => appIds.Contains(a.Id)).ToDictionaryAsync(a => a.Id, a => a.Name);
        var result = byApp.Select(x => new { name = apps.GetValueOrDefault(x.appId, "Unknown"), value = x.count }).ToList();
        return Ok(result);
    }

    [HttpGet("role-distribution")]
    public async Task<IActionResult> GetRoleDistribution()
    {
        var byApp = await _context.Roles
            .GroupBy(r => r.ApplicationId)
            .Select(g => new { appId = g.Key, count = g.Count() })
            .ToListAsync();
        var appIds = byApp.Select(x => x.appId).Distinct().ToList();
        var apps = await _context.Applications.Where(a => appIds.Contains(a.Id)).ToDictionaryAsync(a => a.Id, a => a.Name);
        var result = byApp.Select(x => new { name = apps.GetValueOrDefault(x.appId, "Unknown"), value = x.count }).ToList();
        return Ok(result);
    }

    [HttpGet("active-users")]
    public async Task<IActionResult> GetMostActiveUsers()
    {
        var data = await _context.Users
            .Select(u => new
            {
                u.Username,
                u.Email,
                projectCount = u.UserProjects.Count,
                roleCount = u.UserRoles.Count,
                u.CreatedAt
            })
            .OrderByDescending(x => x.projectCount + x.roleCount)
            .Take(10)
            .ToListAsync();
        return Ok(data);
    }
}
